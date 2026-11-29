param(
  [Parameter(Mandatory = $true)][string]$Exe,
  [Parameter(Mandatory = $true)][long]$Mask,
  [ValidateSet('Idle', 'BelowNormal')][string]$Priority = 'BelowNormal',
  [Parameter(Mandatory = $true)][string]$Arguments
)

$ErrorActionPreference = 'Stop'
$maskText = '0x{0:X}' -f $Mask

function Quote-Argument([string]$Text) {
  if ($Text -ne '' -and $Text -notmatch '[\s"]') { return $Text }
  return '"' + (($Text -replace '(\\*)"', '$1$1\"') -replace '(\\+)$', '$1$1') + '"'
}

try {
  $list = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($Arguments)).TrimEnd("`n").Split("`n")
  $self = [Diagnostics.Process]::GetCurrentProcess()
  $self.ProcessorAffinity = [IntPtr]$Mask
  $self.PriorityClass = $Priority
} catch {
  Write-Output "gentle: refused: the launcher could not lower itself to $Priority on CPU mask $maskText ($($_.Exception.Message)), so Unity did not start"
  exit 75
}

try {
  Add-Type -TypeDefinition @'
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

public static class GentleJob
{
    [StructLayout(LayoutKind.Sequential)]
    struct BasicLimits
    {
        public long PerProcessUserTimeLimit;
        public long PerJobUserTimeLimit;
        public uint LimitFlags;
        public UIntPtr MinimumWorkingSetSize;
        public UIntPtr MaximumWorkingSetSize;
        public uint ActiveProcessLimit;
        public UIntPtr Affinity;
        public uint PriorityClass;
        public uint SchedulingClass;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct IoCounters
    {
        public ulong ReadOperations;
        public ulong WriteOperations;
        public ulong OtherOperations;
        public ulong ReadBytes;
        public ulong WriteBytes;
        public ulong OtherBytes;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct ExtendedLimits
    {
        public BasicLimits Basic;
        public IoCounters Io;
        public UIntPtr ProcessMemoryLimit;
        public UIntPtr JobMemoryLimit;
        public UIntPtr PeakProcessMemoryUsed;
        public UIntPtr PeakJobMemoryUsed;
    }

    const uint LimitAffinity = 0x10;
    const uint LimitPriorityClass = 0x20;
    const uint LimitBreakawayOk = 0x800;
    const uint LimitKillOnJobClose = 0x2000;
    const int ExtendedLimitInformation = 9;

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr CreateJobObject(IntPtr attributes, string name);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool SetInformationJobObject(IntPtr job, int kind, ref ExtendedLimits information, int length);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool AssignProcessToJobObject(IntPtr job, IntPtr process);

    [DllImport("kernel32.dll")]
    static extern IntPtr GetCurrentProcess();

    public static IntPtr Bind(long mask, uint priorityClass)
    {
        IntPtr job = CreateJobObject(IntPtr.Zero, null);
        if (job == IntPtr.Zero) throw new Win32Exception();
        ExtendedLimits information = new ExtendedLimits();
        information.Basic.LimitFlags = LimitAffinity | LimitPriorityClass | LimitBreakawayOk | LimitKillOnJobClose;
        information.Basic.Affinity = new UIntPtr((ulong)mask);
        information.Basic.PriorityClass = priorityClass;
        if (!SetInformationJobObject(job, ExtendedLimitInformation, ref information, Marshal.SizeOf(typeof(ExtendedLimits))))
            throw new Win32Exception();
        if (!AssignProcessToJobObject(job, GetCurrentProcess())) throw new Win32Exception();
        return job;
    }
}
'@
  $classValue = if ($Priority -eq 'Idle') { 0x40 } else { 0x4000 }
  $job = [GentleJob]::Bind($Mask, $classValue)
  Write-Output "gentle: the launcher and everything it starts are in a job held to $Priority on CPU mask $maskText that Windows closes, stopping Unity, when the launcher ends"
} catch {
  Write-Output "gentle: no job object ($($_.Exception.Message)); Unity still inherits the lowering, but would outlive a killed launcher"
}

$info = New-Object Diagnostics.ProcessStartInfo
$info.FileName = $Exe
$info.Arguments = ($list | ForEach-Object { Quote-Argument $_ }) -join ' '
$info.UseShellExecute = $false

try {
  $unity = [Diagnostics.Process]::Start($info)
} catch {
  Write-Output "gentle: refused: Unity.exe did not start ($($_.Exception.Message))"
  exit 75
}

try {
  $unity.PriorityClass = $Priority
  $unity.ProcessorAffinity = [IntPtr]$Mask
  $unity.Refresh()
  $seen = [long]$unity.ProcessorAffinity
  if ($unity.PriorityClass.ToString() -ne $Priority -or $seen -ne $Mask) {
    throw ('Windows reports {0} priority on CPU mask 0x{1:X}' -f $unity.PriorityClass, $seen)
  }
} catch {
  if ($unity.HasExited) {
    Write-Output "gentle: Unity.exe pid $($unity.Id) ended at once with exit code $($unity.ExitCode)"
    exit $unity.ExitCode
  }
  Write-Output "gentle: refused: Unity.exe pid $($unity.Id) could not be held to $Priority on CPU mask $maskText ($($_.Exception.Message)), so it was stopped"
  try {
    $unity.Kill()
  } catch {
    Write-Output "gentle: stopping Unity.exe pid $($unity.Id) failed too ($($_.Exception.Message))"
  }
  exit 75
}

Write-Output "gentle: Unity.exe pid $($unity.Id) started at $Priority priority on CPU mask $maskText; the processes it starts inherit both"
$unity.WaitForExit()
Write-Output "gentle: Unity.exe pid $($unity.Id) ended with exit code $($unity.ExitCode)"
exit $unity.ExitCode

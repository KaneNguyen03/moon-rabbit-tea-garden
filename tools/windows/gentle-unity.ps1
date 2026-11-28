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

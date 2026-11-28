param(
  [Parameter(Mandatory = $true)][string]$Project,
  [Parameter(Mandatory = $true)][long]$Mask,
  [ValidateSet('Idle', 'BelowNormal')][string]$Priority = 'BelowNormal',
  [int]$FindSeconds = 180,
  [int]$PollSeconds = 3
)

$pattern = '-projectpath\s+"?' + [regex]::Escape($Project.TrimEnd('\').ToLowerInvariant()) + '\\?"?(\s|$)'
$deadline = (Get-Date).AddSeconds($FindSeconds)
$tree = @{}
$lowered = @{}
$root = $null
$maskText = '0x{0:X}' -f $Mask

while ($true) {
  $all = @(Get-CimInstance Win32_Process -Property ProcessId, ParentProcessId, Name, CommandLine)
  if ($null -eq $root) {
    $root = $all | Where-Object {
      $_.Name -eq 'Unity.exe' -and $_.CommandLine -and
      $_.CommandLine.ToLowerInvariant().Contains('-batchmode') -and
      $_.CommandLine.ToLowerInvariant() -match $pattern
    } | Select-Object -First 1
    if ($null -eq $root) {
      if ((Get-Date) -gt $deadline) {
        Write-Output "gentle: no batch Unity.exe for $Project appeared in $FindSeconds s; nothing was lowered"
        exit 1
      }
      Start-Sleep -Seconds 1
      continue
    }
    $tree[[int]$root.ProcessId] = $true
  }
  if (-not ($all | Where-Object { $_.ProcessId -eq $root.ProcessId })) {
    Write-Output "gentle: Unity.exe pid $($root.ProcessId) ended"
    exit 0
  }
  $grew = $true
  while ($grew) {
    $grew = $false
    foreach ($process in $all) {
      $id = [int]$process.ProcessId
      if (-not $tree.ContainsKey($id) -and $tree.ContainsKey([int]$process.ParentProcessId)) {
        $tree[$id] = $true
        $grew = $true
      }
    }
  }
  foreach ($id in @($tree.Keys)) {
    if ($lowered.ContainsKey($id)) { continue }
    $lowered[$id] = $true
    try {
      $process = Get-Process -Id $id -ErrorAction Stop
      $process.PriorityClass = $Priority
      $process.ProcessorAffinity = [IntPtr]$Mask
      Write-Output "gentle: $($process.ProcessName) pid $id at $Priority priority on CPU mask $maskText"
    } catch {
      Write-Output "gentle: could not lower pid ${id}: $($_.Exception.Message)"
    }
  }
  Start-Sleep -Seconds $PollSeconds
}

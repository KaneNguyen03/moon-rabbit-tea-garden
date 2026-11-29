param([string]$Out, [int]$Seconds = 1800, [long]$Mask = 0x3F000, [string]$StopFile = "$Out.stop")
$smi = 'C:\Windows\System32\nvidia-smi.exe'
if (-not (Test-Path $smi)) { $smi = 'C:\Program Files\NVIDIA Corporation\NVSMI\nvidia-smi.exe' }
$cpus = [int]$env:NUMBER_OF_PROCESSORS
$last = @{}
$lastTime = Get-Date
$deadline = (Get-Date).AddSeconds($Seconds)
"time,unity_processes,priorities,masks,unity_cpu_pct_of_pc,pc_total_cpu_pct,mask_cpus_avg_pct,other_cpus_avg_pct,gpu_util_pct,gpu_mem_mib" | Set-Content $Out
$seen = $false
while ((Get-Date) -lt $deadline) {
  $now = Get-Date
  $unity = @(Get-Process -Name Unity -ErrorAction SilentlyContinue)
  $samples = (Get-Counter '\Processor(*)\% Processor Time').CounterSamples
  $total = ($samples | Where-Object InstanceName -eq '_total').CookedValue
  $inside = @(); $outside = @()
  foreach ($s in $samples) {
    if ($s.InstanceName -eq '_total') { continue }
    $n = [int]$s.InstanceName
    if (([long]$Mask -shr $n) -band 1) { $inside += $s.CookedValue } else { $outside += $s.CookedValue }
  }
  $in = ($inside | Measure-Object -Average).Average
  $outAvg = ($outside | Measure-Object -Average).Average
  $gpu = (& $smi --query-gpu=utilization.gpu,memory.used --format=csv,noheader,nounits) -replace ' ', ''
  $used = 0.0
  $priorities = @(); $masks = @()
  $current = @{}
  foreach ($p in $unity) {
    try {
      $cpuTime = $p.TotalProcessorTime.TotalSeconds
      $current[$p.Id] = $cpuTime
      if ($last.ContainsKey($p.Id)) { $used += $cpuTime - $last[$p.Id] }
      $priorities += "$($p.Id):$($p.PriorityClass)"
      $masks += ('0x{0:X}' -f [long]$p.ProcessorAffinity)
    } catch {
      $priorities += "$($p.Id):gone"
    }
  }
  $span = ($now - $lastTime).TotalSeconds
  $share = if ($span -gt 0) { 100.0 * $used / ($span * $cpus) } else { 0 }
  "{0},{1},{2},{3},{4:N1},{5:N1},{6:N1},{7:N1},{8}" -f $now.ToString('HH:mm:ss'), $unity.Count, ($priorities -join ' '), (($masks | Sort-Object -Unique) -join ' '), $share, $total, $in, $outAvg, $gpu | Add-Content $Out
  if ($unity.Count -gt 0) { $seen = $true } elseif ($seen -and (Test-Path $StopFile)) { break }
  $last = $current
  $lastTime = $now
  Start-Sleep 5
}

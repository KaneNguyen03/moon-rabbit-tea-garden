param([Parameter(Mandatory = $true)][string]$Path)

if (-not [IO.File]::Exists($Path)) { exit 1 }

try {
  $stream = [IO.File]::Open($Path, [IO.FileMode]::Open, [IO.FileAccess]::ReadWrite, [IO.FileShare]::None)
  $stream.Close()
  exit 1
} catch {
  $problem = $_.Exception
  while ($problem.InnerException) { $problem = $problem.InnerException }
  if ($problem -is [IO.FileNotFoundException] -or $problem -is [IO.DirectoryNotFoundException]) { exit 1 }
  if (($problem.HResult -band 0xFFFF) -in 32, 33) { exit 0 }
  Write-Output "editor-lock: cannot tell whether $Path is held ($($problem.Message))"
  exit 2
}

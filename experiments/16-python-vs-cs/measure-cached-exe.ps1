# Times the JIT build output from the dotnet run cache, started directly without the dotnet CLI.
Set-Location $PSScriptRoot
foreach ($name in 'hello', 'work') {
    $exe = Get-ChildItem "$env:TEMP\dotnet\runfile\$name-*\bin\debug\$name.exe" | Sort-Object LastWriteTime | Select-Object -Last 1
    & $exe.FullName | Out-Null
    $times = 1..20 | ForEach-Object { $sw = [Diagnostics.Stopwatch]::StartNew(); & $exe.FullName | Out-Null; $sw.Elapsed.TotalMilliseconds } | Sort-Object
    "{0,-28} median {1,6:N0} ms" -f "${name}: cached JIT exe", $times[10]
}

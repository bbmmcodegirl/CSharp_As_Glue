# Measures dotnet run timings for code changes vs directive changes.
Set-Location $PSScriptRoot
Set-Content timing.cs "#!/usr/bin/env dotnet`nConsole.WriteLine(`"v1`");"
function Measure-Run($label) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    $out = dotnet run timing.cs 2>&1 | Select-Object -Last 1
    "{0,-22} {1,6:N2}s  {2}" -f $label, $sw.Elapsed.TotalSeconds, $out
}
Measure-Run "first run"
Measure-Run "no change"
Measure-Run "no change"
(Get-Content timing.cs) -replace 'v1','v2' | Set-Content timing.cs; Measure-Run "code change"
Measure-Run "no change"
(Get-Content timing.cs) -replace 'v2','v3' | Set-Content timing.cs; Measure-Run "code change"
(Get-Item timing.cs).LastWriteTime = Get-Date; Measure-Run "touch only"
$c = Get-Content timing.cs; Set-Content timing.cs ($c[0], '#:property Nullable=enable', $c[1]); Measure-Run "property added"
Measure-Run "no change"
$c = Get-Content timing.cs; Set-Content timing.cs ($c[0], '#:package Humanizer@2.14.1', $c[1..9]); Measure-Run "package added"
Measure-Run "no change"
(Get-Content timing.cs) -replace 'v3','v4' | Set-Content timing.cs; Measure-Run "code change"

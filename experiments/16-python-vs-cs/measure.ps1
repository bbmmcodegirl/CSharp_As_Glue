# Compares warm run times of the same script in Python and C#.
param([int]$Runs = 20)
Set-Location $PSScriptRoot
$cases = [ordered]@{
    'hello: python'            = { python hello.py }
    'hello: dotnet run hello.cs' = { dotnet run hello.cs }
    'hello: dotnet hello.cs'   = { dotnet hello.cs }
    'hello: AOT exe'           = { .\publish\hello.exe }
    'work: python'             = { python work.py }
    'work: dotnet run work.cs' = { dotnet run work.cs }
    'work: dotnet work.cs'     = { dotnet work.cs }
    'work: AOT exe'            = { .\publish\work.exe }
}
foreach ($name in $cases.Keys) {
    & $cases[$name] | Out-Null   # warm up, fills the build cache
    $times = 1..$Runs | ForEach-Object {
        $sw = [Diagnostics.Stopwatch]::StartNew(); & $cases[$name] | Out-Null; $sw.Elapsed.TotalMilliseconds
    } | Sort-Object
    "{0,-28} median {1,6:N0} ms   min {2,6:N0} ms" -f $name, $times[[int]($Runs / 2)], $times[0]
}

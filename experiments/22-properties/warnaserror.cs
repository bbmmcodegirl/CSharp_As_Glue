#!/usr/bin/env dotnet
#:property TreatWarningsAsErrors=true
string name = null;
Console.WriteLine($"Hello {name ?? "Melb.NET"}!");

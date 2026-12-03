#!/usr/bin/env dotnet
#:property Nullable=disable
string name = null;
Console.WriteLine($"Hello {name ?? "Melb.NET"}!");

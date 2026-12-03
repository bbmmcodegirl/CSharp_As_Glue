#!/usr/bin/env dotnet
#:project Shared/Shared.csproj
using Shared;

Console.WriteLine(Greeter.Greet(args.Length > 0 ? args[0] : "Melb.NET"));
Console.WriteLine($"Greeter from {typeof(Greeter).Assembly.Location}");

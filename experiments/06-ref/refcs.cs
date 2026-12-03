#!/usr/bin/env dotnet
#:ref includedClass.cs
new IncludedClass(); 
Console.WriteLine($"We have {IncludedClass.Instances} instance(s) of {typeof(IncludedClass).Name}");

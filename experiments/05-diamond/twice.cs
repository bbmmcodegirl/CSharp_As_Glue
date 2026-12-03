#!/usr/bin/env dotnet
#:include includedClass.cs
#:include includedClass.cs
new IncludedClass(); 
Console.WriteLine($"We have {IncludedClass.Instances} instance(s) of {typeof(IncludedClass).Name}");

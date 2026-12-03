#!/usr/bin/env dotnet
#:include a.cs
#:include b.cs
IncludedClass x = A.Make(); IncludedClass y = B.Make();
Console.WriteLine($"IncludedClass.Instances = {IncludedClass.Instances}");
Console.WriteLine($"Types named IncludedClass: {typeof(A).Assembly.GetTypes().Count(t => t.Name == "IncludedClass")}");

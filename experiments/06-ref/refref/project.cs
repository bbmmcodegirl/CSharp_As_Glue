#!/usr/bin/env dotnet
#:ref a.cs
#:ref b.cs
A.Make(); 
B.Make();
Console.WriteLine($"Instances = {IncludedClass.Instances}");
Console.WriteLine($"Assembly of IncludedClass: {typeof(IncludedClass).Assembly.GetName().Name}");
Console.WriteLine($"What was built in {AppContext.BaseDirectory} (dlls only)");
foreach (var f in Directory.GetFiles(AppContext.BaseDirectory, "*.dll")) Console.WriteLine(Path.GetFileName(f));

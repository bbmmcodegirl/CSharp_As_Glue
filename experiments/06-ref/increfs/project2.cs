#!/usr/bin/env dotnet
#:ref a.cs
#:ref b.cs
var x = A.Make(); var y = B.Make();
Console.WriteLine($"x is {x.GetDescription()} / y is {y.GetDescription()}, same type: {x.GetType() == y.GetType()}");
Console.WriteLine($"What was built in {AppContext.BaseDirectory} (dlls only)");
foreach (var f in Directory.GetFiles(AppContext.BaseDirectory, "*.dll")) Console.WriteLine(Path.GetFileName(f));

static class Extensions
{
    public static string GetAssemblyDescription(this Type type)
    {
        var assembly = type.Assembly;
        return $"{assembly.GetName().Name} {assembly.GetName().Version}";
    }
    public static string GetAssemblyDescription(this object ob)
    {
       return GetAssemblyDescription(ob.GetType());
    }
    public static string GetDescription(this object ob)
    {
       return $"{ob.GetType().Name} '{ob}' from assembly {GetAssemblyDescription(ob.GetType())}";
    }
}

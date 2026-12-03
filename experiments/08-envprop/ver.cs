#!/usr/bin/env dotnet
#:property Version=$(BUILD_VERSION)

var money = new Money(0);
Console.WriteLine(money.GetDescription());

record Money(double value);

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

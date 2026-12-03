namespace OldStyle;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($"Hello {(args.Count() > 0 ? string.Join(" ", args) : "Melb.NET")}! ...from a classic main method in .NET {System.Environment.Version}");
    }
}

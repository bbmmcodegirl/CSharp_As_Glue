#!/usr/bin/env dotnet
// Reads "customer<TAB>total" lines from stdin and writes a Markdown table to stdout.
Console.WriteLine("| Customer | Total |");
Console.WriteLine("|---|---:|");
string? line;
while ((line = Console.ReadLine()) != null)
{
    var parts = line.Split('\t');
    Console.WriteLine($"| {parts[0]} | {parts[1]} |");
}

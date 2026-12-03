#!/usr/bin/env dotnet
// Counts words in data.txt and prints the 5 most common.
var counts = File.ReadAllText("data.txt")
    .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
    .CountBy(w => w)
    .OrderByDescending(p => p.Value)
    .Take(5);
foreach (var (word, n) in counts)
    Console.WriteLine($"{word} {n}");

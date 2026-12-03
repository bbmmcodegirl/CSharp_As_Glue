#!/usr/bin/env dotnet
// Reads a CSV file of orders and writes "customer<TAB>amount" lines to stdout.
var file = args.Length > 0 ? args[0] : "orders.csv";
foreach (var line in File.ReadLines(file).Skip(1))
{
    var fields = line.Split(',');
    Console.WriteLine($"{fields[1]}\t{fields[3]}");
}

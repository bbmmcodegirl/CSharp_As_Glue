#!/usr/bin/env dotnet
// Reads "customer<TAB>amount" lines from stdin and writes the total per customer, largest first.
using System.Globalization;

var totals = new Dictionary<string, decimal>();
string? line;
while ((line = Console.ReadLine()) != null)
{
    var parts = line.Split('\t');
    var amount = decimal.Parse(parts[1], CultureInfo.InvariantCulture);
    totals[parts[0]] = totals.GetValueOrDefault(parts[0]) + amount;
}
foreach (var (customer, total) in totals.OrderByDescending(t => t.Value))
    Console.WriteLine($"{customer}\t{total.ToString(CultureInfo.InvariantCulture)}");

#!/usr/bin/env dotnet

Console.WriteLine(Describe(new Declined("Card expired")));

static string Describe(PaymentResult r) => r switch
{
    Approved a => $"Approved {a.Amount}",
    Declined d => $"Declined: {d.Reason}",
    FraudSuspected f => $"Fraud score {f.Score}",
};

record Approved(decimal Amount);
record Declined(string Reason);
record FraudSuspected(int Score);

union PaymentResult(Approved, Declined, FraudSuspected);

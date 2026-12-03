#!/usr/bin/env dotnet
Console.WriteLine(Describe(new Declined("Card expired")));

static string Describe(PaymentResult r) => r switch
{
    Approved a => $"Approved {a.Amount}",
    Declined d => $"Declined: {d.Reason}",
    FraudSuspected f => $"Fraud score {f.Score}",
};

abstract record PaymentResult;
record Approved(decimal Amount) : PaymentResult;
record Declined(string Reason) : PaymentResult;
record FraudSuspected(int Score) : PaymentResult;

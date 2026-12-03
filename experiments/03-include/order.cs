#!/usr/bin/env dotnet
#:include customer.cs
record Order(Customer Customer, decimal Amount);

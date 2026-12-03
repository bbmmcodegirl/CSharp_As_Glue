#!/usr/bin/env dotnet
#:property LangVersion=13
Console.WriteLine("Hello Melb.NET!");
record Cat; record Dog;
union Pet(Cat, Dog);

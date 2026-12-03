#!/usr/bin/env dotnet
#:sdk Microsoft.NET.Sdk.Web
#:package Humanizer@2.14.1
using Humanizer;
var app = WebApplication.Create(args);
var start = DateTime.Now;
app.MapGet("/", () => $"Started {(DateTime.Now - start).Humanize()} ago");
app.Start();
Console.ReadLine();
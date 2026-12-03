#:include domain.cs
#:property Version=1.2.3

var order = new Order(new Customer("Ada"), 42m);
Console.WriteLine(Describe.It(order));
Console.WriteLine($"Assembly version: {typeof(Order).Assembly.GetName().Version}");

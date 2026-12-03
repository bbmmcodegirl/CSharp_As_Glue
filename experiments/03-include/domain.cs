#:include customer.cs
#:include order.cs

static class Describe
{
    public static string It(Order o) => $"{o.Customer.Name} owes {o.Amount}";
}

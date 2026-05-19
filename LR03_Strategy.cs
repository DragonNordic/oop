using System;

interface IDiscountPolicy
{
    decimal Apply(decimal baseAmount);
}

class NoDiscountPolicy : IDiscountPolicy
{
    public decimal Apply(decimal baseAmount)
    {
        return baseAmount;
    }
}

class StudentDiscountPolicy : IDiscountPolicy
{
    public decimal Apply(decimal baseAmount)
    {
        return baseAmount * 0.85m;
    }
}

class SeasonalDiscountPolicy : IDiscountPolicy
{
    private readonly decimal _discountRate;

    public SeasonalDiscountPolicy(decimal discountRate)
    {
        _discountRate = discountRate;
    }

    public decimal Apply(decimal baseAmount)
    {
        return baseAmount * (1 - _discountRate);
    }
}

class Checkout
{
    private IDiscountPolicy _policy;

    public Checkout(decimal subtotal, IDiscountPolicy policy)
    {
        Subtotal = subtotal;
        _policy = policy;
    }

    public decimal Subtotal { get; }

    public void ChangePolicy(IDiscountPolicy policy)
    {
        _policy = policy;
    }

    public void PrintTotal(string label)
    {
        decimal total = _policy.Apply(Subtotal);
        Console.WriteLine($"{label}: {total:F2} UAH");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 3: Strategy");

        var checkout = new Checkout(2500m, new NoDiscountPolicy());
        checkout.PrintTotal("Without discount");

        checkout.ChangePolicy(new StudentDiscountPolicy());
        checkout.PrintTotal("Student discount");

        checkout.ChangePolicy(new SeasonalDiscountPolicy(0.10m));
        checkout.PrintTotal("Seasonal discount (10%)");
    }
}

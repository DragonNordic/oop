using System;
using System.Collections.Generic;

interface IReport
{
    string BuildDescription();
    decimal GetPrice();
}

class BasicReport : IReport
{
    public string BuildDescription()
    {
        return "Monthly analytics report";
    }

    public decimal GetPrice()
    {
        return 500m;
    }
}

abstract class ReportDecorator : IReport
{
    protected readonly IReport Inner;

    protected ReportDecorator(IReport inner)
    {
        Inner = inner;
    }

    public virtual string BuildDescription()
    {
        return Inner.BuildDescription();
    }

    public virtual decimal GetPrice()
    {
        return Inner.GetPrice();
    }
}

class BrandingDecorator : ReportDecorator
{
    public BrandingDecorator(IReport inner) : base(inner)
    {
    }

    public override string BuildDescription()
    {
        return Inner.BuildDescription() + ", custom branding";
    }

    public override decimal GetPrice()
    {
        return Inner.GetPrice() + 120m;
    }
}

class ChartsDecorator : ReportDecorator
{
    public ChartsDecorator(IReport inner) : base(inner)
    {
    }

    public override string BuildDescription()
    {
        return Inner.BuildDescription() + ", advanced charts";
    }

    public override decimal GetPrice()
    {
        return Inner.GetPrice() + 180m;
    }
}

class LegacySmsGateway
{
    public void SendSms(string phone, string text)
    {
        Console.WriteLine($"Legacy SMS => {phone}: {text}");
    }
}

interface IUserNotifier
{
    void Notify(string userId, string message);
}

class SmsNotifierAdapter : IUserNotifier
{
    private readonly LegacySmsGateway _gateway;
    private readonly Dictionary<string, string> _phones;

    public SmsNotifierAdapter(LegacySmsGateway gateway, Dictionary<string, string> phones)
    {
        _gateway = gateway;
        _phones = phones;
    }

    public void Notify(string userId, string message)
    {
        if (!_phones.ContainsKey(userId))
        {
            Console.WriteLine($"No phone found for user {userId}");
            return;
        }

        _gateway.SendSms(_phones[userId], message);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 8: Decorator + Adapter");

        IReport report = new BasicReport();
        report = new BrandingDecorator(report);
        report = new ChartsDecorator(report);

        Console.WriteLine($"Report: {report.BuildDescription()}");
        Console.WriteLine($"Price: {report.GetPrice()} UAH");

        var contacts = new Dictionary<string, string>
        {
            ["u-101"] = "+380501112233",
            ["u-102"] = "+380671234567"
        };

        IUserNotifier notifier = new SmsNotifierAdapter(new LegacySmsGateway(), contacts);
        notifier.Notify("u-101", "Your report is ready");
        notifier.Notify("u-999", "Test message");
    }
}

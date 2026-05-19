using System;
using System.Collections.Generic;

interface IAlertChannel
{
    void Send(AlertMessage message);
}

class AlertMessage
{
    public AlertMessage(string title, string text)
    {
        Title = title;
        Text = text;
    }

    public string Title { get; }
    public string Text { get; }
}

class EmailAlertChannel : IAlertChannel
{
    public void Send(AlertMessage message)
    {
        Console.WriteLine($"[Email] {message.Title}: {message.Text}");
    }
}

class SmsAlertChannel : IAlertChannel
{
    public void Send(AlertMessage message)
    {
        Console.WriteLine($"[SMS] {message.Title}: {message.Text}");
    }
}

class InAppAlertChannel : IAlertChannel
{
    public void Send(AlertMessage message)
    {
        Console.WriteLine($"[InApp] {message.Title}: {message.Text}");
    }
}

abstract class AlertChannelFactory
{
    public abstract IAlertChannel CreateChannel();

    public void Dispatch(AlertMessage message)
    {
        IAlertChannel channel = CreateChannel();
        channel.Send(message);
    }
}

class EmailFactory : AlertChannelFactory
{
    public override IAlertChannel CreateChannel()
    {
        return new EmailAlertChannel();
    }
}

class SmsFactory : AlertChannelFactory
{
    public override IAlertChannel CreateChannel()
    {
        return new SmsAlertChannel();
    }
}

class InAppFactory : AlertChannelFactory
{
    public override IAlertChannel CreateChannel()
    {
        return new InAppAlertChannel();
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 1: Factory Method");

        var events = new List<(AlertChannelFactory Factory, AlertMessage Message)>
        {
            (new EmailFactory(), new AlertMessage("Build", "Build finished successfully")),
            (new SmsFactory(), new AlertMessage("Security", "New login from unknown device")),
            (new InAppFactory(), new AlertMessage("Task", "Code review request was assigned"))
        };

        foreach (var item in events)
        {
            item.Factory.Dispatch(item.Message);
        }
    }
}

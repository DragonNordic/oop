using System;
using System.Collections.Generic;

interface IDeepClone<T>
{
    T Clone();
}

class LessonTemplate : IDeepClone<LessonTemplate>
{
    public string ModuleName { get; set; }
    public int DurationMinutes { get; set; }
    public List<string> Topics { get; set; }

    public LessonTemplate(string moduleName, int durationMinutes, List<string> topics)
    {
        ModuleName = moduleName;
        DurationMinutes = durationMinutes;
        Topics = topics;
    }

    public LessonTemplate Clone()
    {
        return new LessonTemplate(
            ModuleName,
            DurationMinutes,
            new List<string>(Topics)
        );
    }

    public void AddTopic(string topic)
    {
        Topics.Add(topic);
    }

    public void Print()
    {
        Console.WriteLine($"Module: {ModuleName}");
        Console.WriteLine($"Duration: {DurationMinutes} minutes");
        Console.WriteLine($"Topics: {string.Join(", ", Topics)}");
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 2: Prototype");

        var baseTemplate = new LessonTemplate(
            "OOP Basics",
            90,
            new List<string> { "Classes", "Objects", "Encapsulation" }
        );

        LessonTemplate intensive = baseTemplate.Clone();
        intensive.ModuleName = "OOP Basics (Intensive)";
        intensive.DurationMinutes = 120;
        intensive.AddTopic("SOLID intro");

        LessonTemplate shortVersion = baseTemplate.Clone();
        shortVersion.ModuleName = "OOP Basics (Short)";
        shortVersion.DurationMinutes = 60;

        Console.WriteLine("Original template:");
        baseTemplate.Print();

        Console.WriteLine("Cloned templates:");
        intensive.Print();
        shortVersion.Print();
    }
}

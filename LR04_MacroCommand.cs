using System;
using System.Collections.Generic;

interface IActionCommand
{
    void Execute();
}

class ValidateRequestCommand : IActionCommand
{
    public void Execute()
    {
        Console.WriteLine("Request validation completed.");
    }
}

class ReserveResourcesCommand : IActionCommand
{
    public void Execute()
    {
        Console.WriteLine("Compute resources reserved.");
    }
}

class DeployBuildCommand : IActionCommand
{
    public void Execute()
    {
        Console.WriteLine("Build deployed to staging.");
    }
}

class SendDeploymentReportCommand : IActionCommand
{
    public void Execute()
    {
        Console.WriteLine("Deployment report sent to the team.");
    }
}

class MacroCommand : IActionCommand
{
    private readonly List<IActionCommand> _commands = new List<IActionCommand>();

    public void Add(IActionCommand command)
    {
        _commands.Add(command);
    }

    public void Execute()
    {
        foreach (IActionCommand command in _commands)
        {
            command.Execute();
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 4: Macro Command");

        var deploymentPipeline = new MacroCommand();
        deploymentPipeline.Add(new ValidateRequestCommand());
        deploymentPipeline.Add(new ReserveResourcesCommand());
        deploymentPipeline.Add(new DeployBuildCommand());
        deploymentPipeline.Add(new SendDeploymentReportCommand());

        Console.WriteLine("Running deployment pipeline:");
        deploymentPipeline.Execute();
    }
}

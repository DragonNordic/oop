using System;

class AccessContext
{
    public AccessContext(string role, int failedLogins, bool isWithinOfficeHours)
    {
        Role = role;
        FailedLogins = failedLogins;
        IsWithinOfficeHours = isWithinOfficeHours;
    }

    public string Role { get; }
    public int FailedLogins { get; }
    public bool IsWithinOfficeHours { get; }
}

interface IRuleExpression
{
    bool Interpret(AccessContext context);
}

class RoleExpression : IRuleExpression
{
    private readonly string _requiredRole;

    public RoleExpression(string requiredRole)
    {
        _requiredRole = requiredRole;
    }

    public bool Interpret(AccessContext context)
    {
        return string.Equals(context.Role, _requiredRole, StringComparison.OrdinalIgnoreCase);
    }
}

class MaxFailedLoginsExpression : IRuleExpression
{
    private readonly int _limit;

    public MaxFailedLoginsExpression(int limit)
    {
        _limit = limit;
    }

    public bool Interpret(AccessContext context)
    {
        return context.FailedLogins <= _limit;
    }
}

class OfficeHoursExpression : IRuleExpression
{
    public bool Interpret(AccessContext context)
    {
        return context.IsWithinOfficeHours;
    }
}

class AndExpression : IRuleExpression
{
    private readonly IRuleExpression _left;
    private readonly IRuleExpression _right;

    public AndExpression(IRuleExpression left, IRuleExpression right)
    {
        _left = left;
        _right = right;
    }

    public bool Interpret(AccessContext context)
    {
        return _left.Interpret(context) && _right.Interpret(context);
    }
}

class OrExpression : IRuleExpression
{
    private readonly IRuleExpression _left;
    private readonly IRuleExpression _right;

    public OrExpression(IRuleExpression left, IRuleExpression right)
    {
        _left = left;
        _right = right;
    }

    public bool Interpret(AccessContext context)
    {
        return _left.Interpret(context) || _right.Interpret(context);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 6: Interpreter");

        IRuleExpression adminRule = new AndExpression(
            new RoleExpression("Admin"),
            new MaxFailedLoginsExpression(2)
        );

        IRuleExpression supportRule = new AndExpression(
            new RoleExpression("Support"),
            new OfficeHoursExpression()
        );

        IRuleExpression accessRule = new OrExpression(adminRule, supportRule);

        var user1 = new AccessContext("Admin", 1, false);
        var user2 = new AccessContext("Support", 0, true);
        var user3 = new AccessContext("Support", 0, false);

        Console.WriteLine($"User1 access: {accessRule.Interpret(user1)}");
        Console.WriteLine($"User2 access: {accessRule.Interpret(user2)}");
        Console.WriteLine($"User3 access: {accessRule.Interpret(user3)}");
    }
}

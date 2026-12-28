using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class HrTools
{
    public static readonly AITool[] All =
    [
        AIFunctionFactory.Create(FindEmployeeId),
        AIFunctionFactory.Create(GetLeaveBalance),
        AIFunctionFactory.Create(GetNextPayDate)
    ];

    [Description("Finds the ID of an employee by full name.")]
    private static string? FindEmployeeId(string fullName)
    {
        return fullName.ToUpperInvariant() switch
        {
            "SARAH KIM" => "E001",
            "LAURA PEREZ" => "E002",
            _ => null
        };
    }

    [Description("Returns how many days of annual leave an employee has left.")]
    private static int? GetLeaveBalance([Description("The employee ID, for example E001")] string employeeId)
    {
        return employeeId switch
        {
            "E001" => 14,
            "E002" => 3,
            _ => null
        };
    }

    [Description("Returns the next pay date of an employee.")]
    private static DateOnly? GetNextPayDate([Description("The employee ID, for example E001")] string employeeId)
    {
        return employeeId switch
        {
            "E001" => new DateOnly(2027, 1, 29),
            "E002" => new DateOnly(2027, 1, 15),
            _ => null
        };
    }
}

// Çalışan ID'si, izin bakiyesi ve maaş günü için üç insan kaynakları tool'unu tanımlar.

using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.ToolSelection;

public static class HrTools
{
    public readonly static AITool[] All =
    [
        AIFunctionFactory.Create(FindEmployeeId),
        AIFunctionFactory.Create(GetLeaveBalance),
        AIFunctionFactory.Create(GetNextPayDate)
    ];

    [Description("Bir çalışanın ID'sini tam adıyla bulur.")]
    private static string? FindEmployeeId(string fullName)
    {
        return fullName.ToUpperInvariant() switch
        {
            "SARAH KIM" => "E001",
            "LAURA PEREZ" => "E002",
            _ => null
        };
    }

    [Description("Bir çalışanın kaç gün yıllık izni kaldığını döndürür.")]
    private static int? GetLeaveBalance([Description("Çalışan ID'si, örneğin E001")] string employeeId)
    {
        return employeeId switch
        {
            "E001" => 14,
            "E002" => 3,
            _ => null
        };
    }

    [Description("Bir çalışanın sonraki maaş ödeme tarihini döndürür.")]
    private static DateOnly? GetNextPayDate([Description("Çalışan ID'si, örneğin E001")] string employeeId)
    {
        return employeeId switch
        {
            "E001" => new DateOnly(2027, 1, 29),
            "E002" => new DateOnly(2027, 1, 15),
            _ => null
        };
    }
}

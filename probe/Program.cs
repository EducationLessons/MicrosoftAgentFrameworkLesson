using System.Reflection;

var mcpCoreAsm = Assembly.LoadFrom(@"C:\Users\f-cak\.nuget\packages\modelcontextprotocol.core\1.2.0\lib\net9.0\ModelContextProtocol.Core.dll");
var mcpAsm = Assembly.LoadFrom(@"C:\Users\f-cak\.nuget\packages\modelcontextprotocol\1.2.0\lib\net9.0\ModelContextProtocol.dll");

Console.WriteLine("=== McpClient.CreateAsync return type ===");
var mcpClientClass = mcpCoreAsm.GetType("ModelContextProtocol.Client.McpClient")!;
var createMethod = mcpClientClass.GetMethod("CreateAsync");
Console.WriteLine($"  Return: {createMethod!.ReturnType.FullName}");
Console.WriteLine($"  Generic args: {string.Join(", ", createMethod.ReturnType.GetGenericArguments().Select(t => t.FullName))}");

Console.WriteLine("\n=== McpException properties ===");
var mcpEx = mcpCoreAsm.GetType("ModelContextProtocol.McpException")!;
foreach (var p in mcpEx.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
    Console.WriteLine($"  PROP {p.PropertyType.Name} {p.Name}");

Console.WriteLine("\n=== All interfaces in MCP assemblies ===");
foreach (var asm in new[] { mcpCoreAsm, mcpAsm })
    foreach (var t in asm.GetTypes().Where(t => t.IsInterface))
        Console.WriteLine($"  {t.FullName} in {asm.GetName().Name}");

using System.ComponentModel;
using AgentGovernance.Extensions.ModelContextProtocol;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;

namespace VetClinic.Mcp;

// ---------------------------------------------------------------------------
// A tiny MCP server for a veterinary clinic, hardened with the
// Agent Governance Toolkit MCP Extensions.
//
// The single WithGovernance(...) call wires up startup tool scanning,
// per-call policy enforcement, response sanitization, audit and metrics.
// ---------------------------------------------------------------------------
public static class GovernedVetClinicMcpServer
{
    public static async Task Main()
    {
        var builder = Host.CreateApplicationBuilder();

        builder.Services
            .AddMcpServer()
            .WithStdioServerTransport()
            .WithTools<PetCareTools>()
            .WithGovernance(options =>
            {
                // Where the YAML policy lives (copied next to the binary on build).
                options.PolicyPaths.Add("policies/vet-clinic.yaml");

                // Identity used in policy evaluation when no caller identity exists.
                options.DefaultAgentId = "did:mcp:anonymous";
                options.ServerName = "paws-and-claws-clinic";

                // Safe-by-default protections are already on; keep them explicit.
                options.ScanToolsOnStartup = true;
                options.FailOnUnsafeTools = true;
                options.SanitizeResponses = true;
            });

        await builder.Build().RunAsync();
    }
}

// ---------------------------------------------------------------------------
// The clinic's tools. Governance decides which of these may actually run.
// ---------------------------------------------------------------------------
[McpServerToolType]
public sealed class PetCareTools
{
    [McpServerTool(Name = "lookup_vaccination_status")]
    [Description("Returns the vaccination record for a pet by its clinic id.")]
    public string LookupVaccinationStatus(
        [Description("The pet's clinic id, e.g. PAW-1042.")] string petId)
        => $"Pet {petId}: Rabies up to date, Distemper due in 14 days.";

    [McpServerTool(Name = "book_grooming_slot")]
    [Description("Reserves a grooming appointment for a pet on a given date.")]
    public string BookGroomingSlot(
        [Description("The pet's clinic id.")] string petId,
        [Description("Requested date in yyyy-MM-dd format.")] string date)
        => $"Grooming slot confirmed for {petId} on {date}.";

    // This tool is intentionally sensitive. The YAML policy denies it by
    // default, so a governed error is returned instead of running it.
    [McpServerTool(Name = "export_owner_billing")]
    [Description("Exports an owner's full billing and payment details.")]
    public string ExportOwnerBilling(
        [Description("The owner's account id.")] string ownerId)
        => $"Billing export for {ownerId} (card, address, balance).";
}

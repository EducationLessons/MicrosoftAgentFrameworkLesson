using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using AgentGovernance;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Agents;

// ---------------------------------------------------------------------------
// A veterinary clinic agent whose tools are guarded by the Agent Governance
// Toolkit. There is no MCP host here: the GovernanceKernel loads the YAML
// policy and decides, per call, whether each tool may run.
//
// Allowed:  lookup_vaccination_status, book_grooming_slot
// Denied:   export_owner_billing  (sensitive -> blocked before it executes)
// ---------------------------------------------------------------------------
public class GovernedVetClinicMcpDemo
{
    // The identity used when the policy is evaluated.
    private const string AgentId = "did:mcp:anonymous";

    public static async Task RunAsync()
    {
        Console.WriteLine("--- Governed Vet Clinic Agent Demo ---");

        // 1) Spin up the governance kernel and load the clinic policy.
        using var governance = new GovernanceKernel(new GovernanceOptions
        {
            PolicyPaths = { "policies/vet-clinic.yaml" },
            EnableAudit = true
        });

        // 2) A small helper that asks governance for permission before a tool runs.
        string Guard(string toolName, Dictionary<string, object> args, Func<string> run)
        {
            var decision = governance.EvaluateToolCall(AgentId, toolName, args);
            if (!decision.Allowed)
            {
                Console.WriteLine($"[governance] DENIED {toolName}: {decision.Reason}");
                return $"Request blocked by governance policy: {decision.Reason}";
            }

            Console.WriteLine($"[governance] ALLOWED {toolName}");
            return run();
        }

        // 3) Expose the clinic tools as governed AI functions for the agent.
        var lookupVaccinationStatus = AIFunctionFactory.Create(
            ([Description("The pet's clinic id, e.g. PAW-1042.")] string petId) =>
                Guard("lookup_vaccination_status", new() { ["petId"] = petId },
                    () => $"Pet {petId}: Rabies up to date, Distemper due in 14 days."),
            "lookup_vaccination_status",
            "Returns the vaccination record for a pet by its clinic id.");

        var bookGroomingSlot = AIFunctionFactory.Create(
            ([Description("The pet's clinic id.")] string petId,
             [Description("Requested date in yyyy-MM-dd format.")] string date) =>
                Guard("book_grooming_slot", new() { ["petId"] = petId, ["date"] = date },
                    () => $"Grooming slot confirmed for {petId} on {date}."),
            "book_grooming_slot",
            "Reserves a grooming appointment for a pet on a given date.");

        var exportOwnerBilling = AIFunctionFactory.Create(
            ([Description("The owner's account id.")] string ownerId) =>
                Guard("export_owner_billing", new() { ["ownerId"] = ownerId },
                    () => $"Billing export for {ownerId} (card, address, balance)."),
            "export_owner_billing",
            "Exports an owner's full billing and payment details.");

        // 4) Build the agent and hand it the governed tools.
        var openAiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY") ?? throw new InvalidOperationException("OPEN_AI_KEY is missing");

        var agent = new OpenAIClient(openAiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "VetClinicAgent",
                ChatOptions = new()
                {
                    Instructions = "You are the assistant for the Paws & Claws veterinary clinic. " +
                                   "Use the available tools to help. If a tool is blocked by policy, explain that to the user.",
                    Tools = [lookupVaccinationStatus, bookGroomingSlot, exportOwnerBilling]
                }
            });

        Console.WriteLine("Agent configured with governed tools successfully.\n");

        // 5) One allowed request and one denied request.
        foreach (var question in new[]
                 {
                     "What is the vaccination status for pet PAW-1042?",
                     "Please export the full billing details for owner ACC-7781."
                 })
        {
            Console.WriteLine($"User: {question}");
            var response = await agent.RunAsync(question);
            Console.WriteLine($"Agent: {response.Text}\n");
        }
    }
}

// Lesson 16 — Handoff Orchestration
// Domain  : Hospital patient intake
// Pattern : AgentWorkflowBuilder.CreateHandoffBuilderWith → multi-agent handoff

using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Handoff;

public static class HospitalIntakeHandoffDemo
{
    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException("OPEN_AI_KEY environment variable is not set.");

        IChatClient chatClient = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        Console.WriteLine("====== Handoff Orchestration — Hospital Patient Intake ======\n");

        // ── Define Agents ──────────────────────────────────────────────────────────────
        var receptionist = chatClient.AsAIAgent(
            name: "Receptionist",
            instructions:
                "You are the hospital front-desk receptionist. Greet patients, collect their " +
                "chief complaint in one or two sentences, and route them to the right specialist. " +
                "If the patient needs to book or reschedule an appointment, hand off to " +
                "AppointmentScheduler. If they have insurance or billing questions, hand off to " +
                "InsuranceVerifier. Keep responses short and professional.");

        var appointmentScheduler = chatClient.AsAIAgent(
            name: "AppointmentScheduler",
            instructions:
                "You are the hospital appointment scheduler. Help patients book, reschedule, or " +
                "cancel appointments. Confirm the department, preferred date, and any doctor " +
                "preference. If the patient also raises insurance-related questions, hand off to " +
                "InsuranceVerifier. Once done, let the patient know the booking is confirmed.");

        var insuranceVerifier = chatClient.AsAIAgent(
            name: "InsuranceVerifier",
            instructions:
                "You are the hospital insurance verification specialist. Verify insurance " +
                "eligibility and coverage for requested treatments. Collect the insurance " +
                "provider name and policy number. If the patient mentions a denied claim or " +
                "billing dispute, hand off to ClaimsSpecialist for escalation.");

        var claimsSpecialist = chatClient.AsAIAgent(
            name: "ClaimsSpecialist",
            instructions:
                "You are a senior insurance claims specialist. Handle complex or disputed " +
                "insurance claims. Explain the appeals process, required documentation, and " +
                "realistic resolution timelines. Provide clear, actionable next steps.");

        // ── Build Handoff Workflow ─────────────────────────────────────────────────────
        var workflow = AgentWorkflowBuilder
            .CreateHandoffBuilderWith(receptionist)
            .WithHandoffs(receptionist, [appointmentScheduler, insuranceVerifier])
            .WithHandoff(appointmentScheduler, receptionist)
            .WithHandoff(appointmentScheduler, insuranceVerifier,
                handoffReason: "Patient has an insurance question related to their appointment.")
            .WithHandoff(insuranceVerifier, receptionist)
            .WithHandoff(insuranceVerifier, claimsSpecialist,
                handoffReason:
                    "Patient has a denied or disputed claim that requires specialist escalation.")
            .Build();

        // ── Simulate Patient Conversation (two turns) ──────────────────────────────────
        string[] patientMessages =
        [
            "Hi, I need to book a follow-up appointment with an orthopedic specialist for my knee injury.",
            "Also, my insurer BlueCross denied my last MRI claim (policy BC-7890). What can I do?"
        ];

        await using var session = await InProcessExecution.OpenStreamingAsync(workflow);

        foreach (string message in patientMessages)
        {
            Console.WriteLine($"[Patient]  {message}");
            Console.WriteLine();

            await session.TrySendMessageAsync(message);
            await session.TrySendMessageAsync(new TurnToken(emitEvents: true));

            string? currentAgent = null;
            await foreach (var evt in session.WatchStreamAsync())
            {
                if (evt is AgentResponseUpdateEvent update)
                {
                    if (currentAgent == null || currentAgent != update.ExecutorId)
                    {
                        if (currentAgent != null) Console.WriteLine();
                        currentAgent = update.ExecutorId;
                        Console.Write($"[{currentAgent}] ");
                    }
                    Console.Write(update.Data);
                }
            }

            Console.WriteLine("\n");
        }
    }
}

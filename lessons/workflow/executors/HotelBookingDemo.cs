// HotelBookingDemo.cs
// Demonstrates typed Executor<TInput, TOutput> in a hotel booking pipeline.
//
// Pipeline:
//  BookingRequest
//      └─► BookingValidator  → ValidatedBooking
//              └─► RoomAssigner    → RoomAssignment
//                      └─► ConfirmationSender → string (confirmation message)

using Microsoft.Agents.AI.Workflows;

// ── Step 1: Validate the booking request ────────────────────────────────────

internal sealed class BookingValidator()
    : Executor<BookingRequest, ValidatedBooking>("BookingValidator")
{
    public override async ValueTask<ValidatedBooking> HandleAsync(
        BookingRequest message,
        IWorkflowContext context,
        CancellationToken cancellationToken = default)
    {
        // Simulate a validation call (e.g., checking availability in an external system).
        await Task.Delay(TimeSpan.FromMilliseconds(80), cancellationToken);

        if (message.CheckIn >= message.CheckOut)
            throw new InvalidOperationException("Check-in date must be before check-out date.");

        int nights = (message.CheckOut - message.CheckIn).Days;

        return new ValidatedBooking(
            GuestName: message.GuestName,
            RoomType: message.RoomType,
            CheckIn: message.CheckIn,
            CheckOut: message.CheckOut,
            Nights: nights,
            EstimatedTotal: nights * RatePerNight(message.RoomType));
    }

    private static decimal RatePerNight(string roomType) => roomType switch
    {
        "Suite"   => 350m,
        "Deluxe"  => 200m,
        _         => 120m   // Standard
    };
}

// ── Step 2: Assign a physical room ──────────────────────────────────────────

internal sealed class RoomAssigner()
    : Executor<ValidatedBooking, RoomAssignment>("RoomAssigner")
{
    private static readonly Dictionary<string, string[]> _rooms = new()
    {
        ["Suite"]   = ["S-101", "S-102", "S-103"],
        ["Deluxe"]  = ["D-201", "D-202", "D-203", "D-204"],
        ["Standard"]= ["R-301", "R-302", "R-303", "R-304", "R-305"],
    };

    public override async ValueTask<RoomAssignment> HandleAsync(
        ValidatedBooking message,
        IWorkflowContext context,
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(TimeSpan.FromMilliseconds(60), cancellationToken);

        string[] available = _rooms.GetValueOrDefault(message.RoomType, ["R-301"]);
        // Pick a deterministic room based on guest name length (simulating allocation logic).
        string assignedRoom = available[message.GuestName.Length % available.Length];

        return new RoomAssignment(
            Booking: message,
            RoomNumber: assignedRoom,
            FloorLevel: assignedRoom[0] == 'S' ? "Penthouse" : assignedRoom[0] == 'D' ? "Second" : "Third");
    }
}

// ── Step 3: Send a booking confirmation ─────────────────────────────────────

internal sealed class ConfirmationSender()
    : Executor<RoomAssignment, string>("ConfirmationSender")
{
    public override ValueTask<string> HandleAsync(
        RoomAssignment message,
        IWorkflowContext context,
        CancellationToken cancellationToken = default)
    {
        var b = message.Booking;

        string confirmation =
            $"✔ Booking Confirmed!\n" +
            $"  Guest      : {b.GuestName}\n" +
            $"  Room       : {message.RoomNumber} ({b.RoomType}) — {message.FloorLevel} floor\n" +
            $"  Check-in   : {b.CheckIn:yyyy-MM-dd}\n" +
            $"  Check-out  : {b.CheckOut:yyyy-MM-dd}  ({b.Nights} night(s))\n" +
            $"  Total      : ${b.EstimatedTotal:F2}\n" +
            $"  Confirmation sent to guest: {b.GuestName}.";

        return ValueTask.FromResult(confirmation);
    }
}

// ── Domain records ───────────────────────────────────────────────────────────

internal sealed record BookingRequest(
    string GuestName,
    string RoomType,      // "Standard" | "Deluxe" | "Suite"
    DateOnly CheckIn,
    DateOnly CheckOut);

internal sealed record ValidatedBooking(
    string GuestName,
    string RoomType,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int Nights,
    decimal EstimatedTotal);

internal sealed record RoomAssignment(
    ValidatedBooking Booking,
    string RoomNumber,
    string FloorLevel);

// ── Entry point ──────────────────────────────────────────────────────────────

public static class HotelBookingProgram
{
    public static async Task RunAsync()
    {
        var validator  = new BookingValidator();
        var assigner   = new RoomAssigner();
        var sender     = new ConfirmationSender();

        var workflow = new WorkflowBuilder(validator)
            .AddEdge(validator, assigner)
            .AddEdge(assigner, sender)
            .WithOutputFrom(sender)
            .Build<BookingRequest>();

        var request = new BookingRequest(
            GuestName: "Alice Hartman",
            RoomType: "Deluxe",
            CheckIn: new DateOnly(2026, 6, 15),
            CheckOut: new DateOnly(2026, 6, 18));

        Console.WriteLine("══════ Hotel Booking Pipeline ══════");

        StreamingRun run = await InProcessExecution.StreamAsync(workflow, request);
        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            switch (evt)
            {
                case ExecutorInvokedEvent invoked:
                    Console.WriteLine($"  [STARTED]   {invoked.ExecutorId}");
                    break;
                case ExecutorCompletedEvent completed:
                    Console.WriteLine($"  [COMPLETED] {completed.ExecutorId}");
                    break;
                case WorkflowOutputEvent output:
                    Console.WriteLine($"\n{output.Data}");
                    break;
            }
        }
    }
}

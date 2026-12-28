namespace Part1.ExtensionsAI.Api.Lessons.L1_22_EvaluatingResponses;

public static class ShopQuestions
{
    // Each question has a fact that a program can search for, and a full answer that a judge can compare with.
    public static readonly ShopQuestion Return = new(
        "How long do I have to return a jacket, and what does it cost?",
        "30 days",
        "You have 30 days from delivery to return it. The return is free, and the refund takes up to 5 working days.");

    public static readonly ShopQuestion[] All =
    [
        Return,
        new("What does standard shipping cost?",
            "4.99",
            "Standard shipping costs 4.99 euros. It is free for orders over 50 euros. Delivery takes 2 to 4 working days."),
        new("Can I still change the address of my order?",
            "2 hours",
            "Yes, within 2 hours after the order, on the page My Orders. After that, contact support.")
    ];
}

public record ShopQuestion(string Question, string Fact, string Reference);

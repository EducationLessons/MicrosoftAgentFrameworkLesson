namespace Part1.ExtensionsAI.Api.Lessons.L1_18_HybridSearch;

public static class SampleArticles
{
    public static readonly SampleArticle[] All =
    [
        new(1, "Error E47", "The machine cannot find the water tank. Take the tank out and push it back in until it clicks."),
        new(2, "Error E41", "The drip tray is full. Empty it, dry it and put it back."),
        new(3, "Error E74", "The grinder is blocked. Switch the machine off and remove the beans."),
        new(4, "Your coffee is not hot enough", "Warm the cup first, and choose a higher brewing temperature in the menu."),
        new(5, "Your coffee tastes bitter", "Choose a coarser grind, or use less coffee."),
        new(6, "Remove limescale", "Run the cleaning program with descaler every two months. Hard water needs it more often."),
        new(7, "Milk foam is too thin", "Use cold milk with more fat, and clean the milk pipe after each use."),
        new(8, "Clean the brewing unit", "Take the unit out once a week and rinse it under warm water without soap.")
    ];
}

public record SampleArticle(int Id, string Title, string Body);

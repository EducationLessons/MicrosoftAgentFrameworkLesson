namespace Part1.ExtensionsAI.Api.Lessons.L1_17_VectorDatabases;

public static class SampleBooks
{
    public static readonly SampleBook[] All =
    [
        new(1, "The Last Lighthouse", "Novel", 2, "An old man lives alone on a small island and looks after a light that no ship needs any more."),
        new(2, "Murder on Platform Nine", "Crime", 0, "A detective has one night to find out who killed a passenger on a train that is stuck in the snow."),
        new(3, "The Silent Witness", "Crime", 3, "A judge receives letters from somebody who saw a crime twenty years ago."),
        new(4, "Bread for Beginners", "Cooking", 4, "Simple recipes for your first loaves, with flour, water, salt and a lot of patience."),
        new(5, "Dinner in Twenty Minutes", "Cooking", 1, "Quick meals for busy families who come home late and hungry."),
        new(6, "A Garden on the Balcony", "Hobby", 2, "How to grow tomatoes, herbs and flowers in pots when you live in a flat."),
        new(7, "Walking the High Alps", "Travel", 0, "Twelve mountain routes with maps, huts for the night, and advice about the weather."),
        new(8, "Slow Trains of Europe", "Travel", 5, "Journeys by rail through small towns, for people who are not in a hurry."),
        new(9, "Colony Seven", "Science fiction", 1, "The first families on Mars must repair their air supply before the next dust storm."),
        new(10, "The Robot Who Learned to Lie", "Science fiction", 2, "A household machine keeps a secret to protect the child it looks after.")
    ];
}

public record SampleBook(int Id, string Title, string Genre, int CopiesLeft, string Description);

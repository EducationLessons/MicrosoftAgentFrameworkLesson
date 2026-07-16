using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using MicrosoftAgentFrameworkLesson.ConsoleApp.Models;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson4;

/// <summary>
/// DEMO 5 — Complex Nested Structures
///
/// This demo shows how to work with complex nested structures
/// containing multiple levels of objects and arrays.
/// </summary>
public static class Demo5_ComplexNestedStructures
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 5 — Complex Nested Structures           ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var agent = StructuredOutputSetup.CreateStructuredAgent<BookInfo>(
            chatClient,
            agentName: "BookAnalyzer",
            instructions: "Extract comprehensive book information including nested author " +
                         "details and multiple reviews. Parse the book title, author info " +
                         "(name, nationality, birth year), publication year, genres, ISBN, " +
                         "and user reviews with ratings.",
            schemaDescription: "Book information with nested author and reviews"
        );

        // Example 1: Science fiction book
        Console.WriteLine("── Example 1: Parse science fiction book info ──\n");
        const string bookText1 = """
            "Dune" by Frank Herbert is a landmark science fiction novel published in 1965.
            Frank Herbert was an American author born in 1920. The book is primarily
            science fiction with elements of political thriller and adventure. ISBN: 978-0441172719.
            
            User reviews:
            - Sarah M. (5/5): "Absolutely masterful world-building. A must-read for any sci-fi fan."
            - James T. (4/5): "Complex and rewarding, though the pacing can be slow at times."
            - Maria L. (5/5): "The depth of the political intrigue is unmatched. Herbert was a genius."
            """;

        Console.WriteLine("Book description:");
        Console.WriteLine(bookText1);
        Console.WriteLine("\nExtracting book information...\n");

        var response1 = await agent.RunAsync<BookInfo>(bookText1, serializerOptions: JsonSerializerOptions.Web);
        var book1 = response1.Result;

        Console.WriteLine("Extracted Book Info:");
        StructuredOutputSetup.PrintJson(book1);

        // Example 2: Mystery/thriller book
        Console.WriteLine("\n\n── Example 2: Parse mystery/thriller book info ──\n");
        const string bookText2 = """
            "The Girl with the Dragon Tattoo" by Stieg Larsson, published in 2005,
            is a gripping mystery thriller. Stieg Larsson was a Swedish journalist
            and writer born in 1954. The book blends mystery, crime fiction, and thriller
            genres. ISBN: 978-0307949486.
            
            Reader reviews:
            - BookLover22 (5/5): "Couldn't put it down! The characters are unforgettable."
            - Mike R. (4/5): "Dark and compelling, but quite lengthy."
            - Anna S. (5/5): "Lisbeth Salander is one of the best protagonists in modern fiction."
            - Tom W. (3/5): "Good story but the translation feels a bit rough in places."
            """;

        Console.WriteLine("Book description:");
        Console.WriteLine(bookText2);
        Console.WriteLine("\nExtracting book information...\n");

        var response2 = await agent.RunAsync<BookInfo>(bookText2, serializerOptions: JsonSerializerOptions.Web);
        var book2 = response2.Result;

        Console.WriteLine("Extracted Book Info:");
        StructuredOutputSetup.PrintJson(book2);

        // Demonstrate accessing nested data
        Console.WriteLine("\n\n── Accessing nested data programmatically ──\n");
        Console.WriteLine($"Book: {book2?.Title}");
        Console.WriteLine($"Author: {book2?.Author?.Name} ({book2?.Author?.Nationality}, born {book2?.Author?.BirthYear})");
        Console.WriteLine($"Average Rating: {book2?.Reviews?.Average(r => r.Rating ?? 0):F1}/5");
        Console.WriteLine($"Number of Reviews: {book2?.Reviews?.Count}");

        Console.WriteLine("\n✓ Demo 5 completed successfully!");
    }
}

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using MicrosoftAgentFrameworkLesson.ConsoleApp.Models;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson4;

/// <summary>
/// DEMO 3 — Recipe Parsing from Text
///
/// This demo shows how to parse recipe information from
/// natural language descriptions into structured format.
/// </summary>
public static class Demo3_RecipeParsing
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 3 — Recipe Parsing with Structure       ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var agent = StructuredOutputSetup.CreateStructuredAgent<RecipeInfo>(
            chatClient,
            agentName: "RecipeParser",
            instructions: "You are a recipe parsing assistant. Extract recipe name, " +
                         "cuisine type, preparation time, servings, ingredients list, " +
                         "and cooking steps from recipe descriptions.",
            schemaDescription: "Recipe with name, cuisine, prep time, servings, ingredients, and steps"
        );

        // Example 1: Italian pasta
        Console.WriteLine("── Example 1: Parse Italian pasta recipe ──\n");
        const string recipe1 = """
            Classic Carbonara
            
            This authentic Italian pasta dish takes about 25 minutes to prepare
            and serves 4 people. You'll need 400g spaghetti, 200g guanciale or
            pancetta, 4 large eggs, 100g Pecorino Romano cheese (grated), and
            freshly ground black pepper.
            
            Start by bringing a large pot of salted water to boil. Cut the guanciale
            into small cubes and fry in a pan until crispy. In a bowl, whisk the eggs
            with grated cheese and black pepper. Cook the spaghetti until al dente,
            drain (save some pasta water), then mix with the guanciale. Remove from
            heat and quickly stir in the egg mixture, adding pasta water to create
            a creamy sauce. Serve immediately with extra cheese.
            """;

        Console.WriteLine("Recipe description:");
        Console.WriteLine(recipe1);
        Console.WriteLine("\nParsing recipe...\n");

        var response1 = await agent.RunAsync<RecipeInfo>(recipe1, serializerOptions: JsonSerializerOptions.Web);
        var recipeInfo1 = response1.Result;

        Console.WriteLine("Parsed Recipe:");
        StructuredOutputSetup.PrintJson(recipeInfo1);

        // Example 2: Thai curry
        Console.WriteLine("\n\n── Example 2: Parse Thai curry recipe ──\n");
        const string recipe2 = """
            Thai Green Curry with Chicken
            
            A flavorful Thai dish ready in 30 minutes, serving 6 people. Ingredients:
            500g chicken breast (cubed), 2 tablespoons green curry paste, 400ml coconut milk,
            1 cup bamboo shoots, 2 Thai eggplants (quartered), 1 red bell pepper (sliced),
            handful of Thai basil, 2 tablespoons fish sauce, 1 tablespoon palm sugar, and
            jasmine rice for serving.
            
            Heat oil in a wok, fry curry paste for 1 minute until fragrant. Add chicken
            and cook until sealed. Pour in coconut milk and bring to simmer. Add vegetables
            and cook for 10 minutes. Season with fish sauce and sugar. Add basil leaves
            just before serving. Serve hot with steamed jasmine rice.
            """;

        Console.WriteLine("Recipe description:");
        Console.WriteLine(recipe2);
        Console.WriteLine("\nParsing recipe...\n");

        var response2 = await agent.RunAsync<RecipeInfo>(recipe2, serializerOptions: JsonSerializerOptions.Web);
        var recipeInfo2 = response2.Result;

        Console.WriteLine("Parsed Recipe:");
        StructuredOutputSetup.PrintJson(recipeInfo2);

        Console.WriteLine("\n✓ Demo 3 completed successfully!");
    }
}

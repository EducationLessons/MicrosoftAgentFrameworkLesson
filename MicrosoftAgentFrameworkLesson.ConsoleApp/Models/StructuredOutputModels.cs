using System.Text.Json.Serialization;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Models;

/// <summary>
/// Product information extracted from text
/// </summary>
public class ProductInfo
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("brand")]
    public string? Brand { get; set; }

    [JsonPropertyName("price")]
    public decimal? Price { get; set; }

    [JsonPropertyName("category")]
    public string? Category { get; set; }

    [JsonPropertyName("features")]
    public List<string>? Features { get; set; }
}

/// <summary>
/// Event planning information
/// </summary>
public class EventPlan
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("date")]
    public string? Date { get; set; }

    [JsonPropertyName("location")]
    public string? Location { get; set; }

    [JsonPropertyName("attendees")]
    public int? Attendees { get; set; }

    [JsonPropertyName("budget")]
    public decimal? Budget { get; set; }

    [JsonPropertyName("activities")]
    public List<string>? Activities { get; set; }
}

/// <summary>
/// Recipe information parsed from description
/// </summary>
public class RecipeInfo
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("cuisine")]
    public string? Cuisine { get; set; }

    [JsonPropertyName("preparation_time_minutes")]
    public int? PreparationTimeMinutes { get; set; }

    [JsonPropertyName("servings")]
    public int? Servings { get; set; }

    [JsonPropertyName("ingredients")]
    public List<string>? Ingredients { get; set; }

    [JsonPropertyName("steps")]
    public List<string>? Steps { get; set; }
}

/// <summary>
/// Book information for complex nested structure demo
/// </summary>
public class BookInfo
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("author")]
    public AuthorInfo? Author { get; set; }

    [JsonPropertyName("publication_year")]
    public int? PublicationYear { get; set; }

    [JsonPropertyName("genres")]
    public List<string>? Genres { get; set; }

    [JsonPropertyName("reviews")]
    public List<Review>? Reviews { get; set; }

    [JsonPropertyName("isbn")]
    public string? Isbn { get; set; }
}

public class AuthorInfo
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("nationality")]
    public string? Nationality { get; set; }

    [JsonPropertyName("birth_year")]
    public int? BirthYear { get; set; }
}

public class Review
{
    [JsonPropertyName("reviewer")]
    public string? Reviewer { get; set; }

    [JsonPropertyName("rating")]
    public int? Rating { get; set; }

    [JsonPropertyName("comment")]
    public string? Comment { get; set; }
}

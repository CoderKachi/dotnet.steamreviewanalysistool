using System.Text.Json.Serialization;

public class AuthorModel
{
    public static string fields =             
        "steamid," +
        "personaname," +
        "num_games_owned," +
        "num_reviews," +
        "playtime_forever," +
        "playtime_last_two_weeks," +
        "playtime_at_review," +
        "deck_playtime_at_review," +
        "last_played";

    [JsonPropertyName("steamid")]
    public string? steamID { get; set; }

    [JsonPropertyName("personaname")]
    public string? personaName { get; set; } 

    [JsonPropertyName("num_games_owned")]
    public int numGamesOwned { get; set; }

    [JsonPropertyName("num_reviews")]
    public int numReviews { get; set; }

    [JsonPropertyName("playtime_forever")]
    public int playtimeForever { get; set; }

    [JsonPropertyName("playtime_last_two_weeks")]
    public int playtimeLastTwoWeeks { get; set; }

    [JsonPropertyName("playtime_at_review")]
    public int playtimeAtReview { get; set; }

    [JsonPropertyName("deck_playtime_at_review")]
    public int deckPlaytimeAtReview { get; set; }

    [JsonPropertyName("last_played")]
    public long lastPlayed { get; set; }
}
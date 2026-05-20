using System.Text.Json.Serialization;

public class ReviewModel
{
    public static string fields =
        "recommendationid," +
        "steamid," +
        "language," +
        "review," +
        "review_simplified," +
        "timestamp_created," +
        "timestamp_updated," +
        "voted_up," +
        "votes_up," +
        "votes_funny," +
        "weighted_vote_score," +
        "comment_count," +
        "steam_purchase," +
        "received_for_free," +
        "written_during_early_access," +
        "developer_response," +
        "timestamp_dev_responded," +
        "primarily_steam_deck";

    [JsonPropertyName("recommendationid")]
    public string? recommendationID { get; set; }

    [JsonPropertyName("language")]
    public string? language { get; set; }

    [JsonPropertyName("review")]
    public string? text { get; set; }

    [JsonPropertyName("timestamp_created")]
    public long timestampCreated { get; set; }

    [JsonPropertyName("timestamp_updated")]
    public long timestampUpdated { get; set; }

    [JsonPropertyName("voted_up")]
    public bool votedUp { get; set; }

    [JsonPropertyName("votes_up")]
    public int votesUp { get; set; }

    [JsonPropertyName("votes_funny")]
    public int votesFunny { get; set; }

    [JsonConverter(typeof(JsonDoubleConverter))]
    public double? weightedVoteScore { get; set; }

    [JsonPropertyName("comment_count")]
    public int commentCount { get; set; }

    [JsonPropertyName("steam_purchase")]
    public bool wasSteamPurchase { get; set; }

    [JsonPropertyName("received_for_free")]
    public bool wasReceivedForFree { get; set; }

    [JsonPropertyName("written_during_early_access")]
    public bool wasWrittenDuringEarlyAccess { get; set; }

    [JsonPropertyName("developer_response")]
    public string? developerResponse { get; set; }

    [JsonPropertyName("timestamp_dev_responded")]
    public long timestampDevResponded { get; set; }

    [JsonPropertyName("primarily_steam_deck")]
    public bool primarilySteamDeck { get; set; }

    // Nested object
    [JsonPropertyName("author")]
    public AuthorModel? author { get; set; }
}
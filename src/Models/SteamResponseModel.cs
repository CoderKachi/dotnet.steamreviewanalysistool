using System.Text.Json.Serialization;

public class SteamResponseModel
{
    [JsonPropertyName("success")]
    public int? success { get; set; }

    [JsonPropertyName("query_summary")]
    public QuerySummaryModel? querySummary { get; set; }

    [JsonPropertyName("reviews")]
    public List<ReviewModel>? reviews { get; set; }

    public string? cursor { get; set; }
}

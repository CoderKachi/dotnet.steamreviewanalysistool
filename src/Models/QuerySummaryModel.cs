using System.Text.Json.Serialization;

public class QuerySummaryModel
{
    public static string fields =
        "review_score,"+
        "review_score_desc,"+
        "total_positive,"+
        "total_negative,"+
        "total_reviews";

    [JsonPropertyName("review_score")]
    public int reviewScore { get; set; }

    [JsonPropertyName("review_score_desc")]
    public string? reviewScoreDescription { get; set; }

    [JsonPropertyName("total_positive")]
    public int totalPositive { get; set; }

    [JsonPropertyName("total_negative")]
    public int totalNegative { get; set; }

    [JsonPropertyName("total_reviews")]
    public int totalReviews { get; set; }
}

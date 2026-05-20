using System.Text.Json;
using System.Net;

/// <summary>
/// Fetches reviews from a steam app (appID) via Steam Web API
/// </summary>
public class SteamReviewFetcher
{
    public async Task Fetch(int appID, int nGramSize = 4)
    {
        int fetchLimit = -1;
        int fetchRetries = 3;
        using HttpClient client = new HttpClient();
        var options = new JsonSerializerOptions{PropertyNameCaseInsensitive = false};

        using StreamWriter summaryWriter = new StreamWriter("query_summary.csv");
        using StreamWriter reviewWriter = new StreamWriter("reviews.csv");
        using StreamWriter authorWriter = new StreamWriter("authors.csv");

        summaryWriter.WriteLine(QuerySummaryModel.fields);
        reviewWriter.WriteLine(ReviewModel.fields);
        authorWriter.WriteLine(AuthorModel.fields);

        string? cursor = "*";
        int totalFetched = 0;
        bool summaryWritten = false;

        Dictionary<string, NGramInfo> nGramDictionary = new Dictionary<string, NGramInfo>(2000000);
        HashSet<string> nGramUnique = new HashSet<string>();
        
        while (true)
        {
            if (fetchRetries <= 0)
            {
                if (totalFetched <= 0)
                {
                    ConsoleVibrant.WriteLine(ConsoleColor.Red, "Failed to fetch any reviews!");
                }
                else
                {
                    ConsoleVibrant.WriteLine(ConsoleColor.DarkYellow, $"Fetch incomplete {totalFetched} / {fetchLimit}");
                }
                break;
            }

            string? encodedCursor = WebUtility.UrlEncode(cursor);
            string url = $"https://store.steampowered.com/appreviews/{appID}" + $"?json=1&filter=recent&language=all&cursor={encodedCursor}&num_per_page=100";
            string? response = await client.GetStringAsync(url);

            /// Test appIDs
            /// 1471410 (SYNTHETIK 2, 3k~)
            /// 3065800 (Marathon, 35k~)
            /// 3241660 (R.E.P.O, 300k~)
            SteamResponseModel? data = JsonSerializer.Deserialize<SteamResponseModel>(response, options);
            if (data == null || data.success != 1)
            {
                ConsoleVibrant.WriteLine(ConsoleColor.Red, "Failed to get data from Steam!");
                break;
            }

            /// query_summary.csv
            /// 
            if (!summaryWritten && data.querySummary != null)
            {
                summaryWriter.WriteLine
                (
                    $"{data.querySummary.reviewScore}," +
                    $"{Escape(data.querySummary.reviewScoreDescription)}," +
                    $"{data.querySummary.totalPositive}," +
                    $"{data.querySummary.totalNegative}," +
                    $"{data.querySummary.totalReviews}"
                );

                summaryWritten = true;

                fetchLimit = fetchLimit == -1 ? data.querySummary.totalReviews : fetchLimit;
            }

            if (data.reviews == null || data.reviews.Count == 0)
            {
                ConsoleVibrant.WriteLine(ConsoleColor.Red, "Failed!");
                ConsoleVibrant.WriteLine(ConsoleColor.DarkYellow, $"Attempts left {fetchRetries} / 3");
                fetchRetries--;
                await Task.Delay(360);
                continue;
            }
            else
            {
                fetchRetries = 3;
            }

            foreach (ReviewModel review in data.reviews)
            {
                /// author.csv
                /// 
                AuthorModel? author = review.author;
                if (author != null)
                {
                    authorWriter.WriteLine
                    (
                        $"{Escape(author.steamID)}," +
                        $"{Escape(author.personaName)}," +
                        $"{author.numGamesOwned}," +
                        $"{author.numReviews}," +
                        $"{author.playtimeForever}," +
                        $"{author.playtimeLastTwoWeeks}," +
                        $"{author.playtimeAtReview}," +
                        $"{author.deckPlaytimeAtReview}," +
                        $"{author.lastPlayed}"
                    );
                }

                /// review.csv
                /// 
                bool isEnglish = review.language == "english";
                string? reviewTextSimplified = isEnglish ? Pipeline.SimplifyString(review.text) : review.text;
                reviewWriter.WriteLine
                (
                    $"{Escape(review.recommendationID)}," +
                    $"{Escape(review.author == null ? "" : review.author.steamID)}," +
                    $"{Escape(review.language)}," +
                    $"{Escape(review.text)}," +
                    $"{Escape(reviewTextSimplified)}," +
                    $"{review.timestampCreated}," +
                    $"{review.timestampUpdated}," +
                    $"{review.votedUp}," +
                    $"{review.votesUp}," +
                    $"{review.votesFunny}," +
                    $"{review.weightedVoteScore}," +
                    $"{review.commentCount}," +
                    $"{review.wasSteamPurchase}," +
                    $"{review.wasReceivedForFree}," +
                    $"{review.wasWrittenDuringEarlyAccess}," +
                    $"{Escape(review.developerResponse)}," +
                    $"{review.timestampDevResponded}," +
                    $"{review.primarilySteamDeck}"
                );

                for (int length = 1; length <= nGramSize; length++)
                {
                    if (!isEnglish) continue;
                    nGramUnique.Clear();

                    foreach (string gram in Pipeline.GenerateNGrams(reviewTextSimplified, length))
                    {
                        nGramUnique.Add(gram);
                    }

                    foreach (string gram in nGramUnique)
                    {
                        if (nGramDictionary.TryGetValue(gram, out NGramInfo nGramInfo))
                        {
                            nGramInfo.frequency += 1;
                            
                            if (review.votedUp)
                            {
                                nGramInfo.votesUp += 1;
                            }

                            nGramDictionary[gram] = nGramInfo;
                        }
                        else
                        {
                            nGramDictionary[gram] = new NGramInfo(1, review.votedUp ? 1 : 0, length);
                        }
                    }
                }

                totalFetched++;
                App.DisplayProgressBar(totalFetched, fetchLimit);
            }

            string? previousCursor = cursor;
            cursor = data.cursor;
            if (cursor == previousCursor) break;

            if (fetchLimit != -1 && totalFetched >= fetchLimit) break;
        }

        /// review_simplified_ngram.csv
        /// 
        if (nGramDictionary.Count > 0)
        {
            using StreamWriter ngramWriter = new StreamWriter("review_simplified_ngram.csv");
            ngramWriter.WriteLine(NGramModel.fields);

            foreach (var pair in nGramDictionary)
            {
                ngramWriter.WriteLine
                (
                    $"{Escape(pair.Key)}," +
                    $"{pair.Value.length}," +
                    $"{pair.Value.frequency}," +
                    $"{pair.Value.votesUp}"
                );
            }
        }
    }

    private string Escape(string? input)
    {
        if (string.IsNullOrEmpty(input)) return "\"\"";

        string cleaned = input
            .Replace("\r\n", " ")
            .Replace("\n", " ")
            .Replace("\r", " ");

        return $"\"{cleaned.Replace("\"", "\"\"")}\"";
    }
}
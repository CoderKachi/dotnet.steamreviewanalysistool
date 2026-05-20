using System.Text.RegularExpressions;

/// <summary>
/// Data Processing helper methods.
/// </summary>
public static class Pipeline
{
    static readonly HashSet<string> StopWordFilter = new()
    {
        "a","an","the",
        "this","that","these","those",

        "in","on","at",
        "and","or",
        "are","was","were",
        "for","with","from",

        "is","of","to",

        "i","me","my","mine","im","ive",
        "you","your",
        "he","him","his",
        "she","her",
        "they","them","their",
        "we","us","our",

        "it","its","if","but"
    };

    public static string StripSymbols(string input)
    {
        input = input.ToLowerInvariant();

        input = Regex.Replace(input, @"[^a-z0-9\s]", "");

        return input;
    }

    public static string RemoveStopWords(string input)
    {
        string[] splitInput = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        List<string> splitInputProcessed = new List<string>();

        foreach (string word in splitInput)
        {
            if (!StopWordFilter.Contains(word) && word.Length > 1)
            {
                splitInputProcessed.Add(word);
            }
        }

        input = string.Join(" ", splitInputProcessed);
        return input;
    }

    public static string RemoveTrailingWhitespace(string input)
    {
        return Regex.Replace(input, @"\s+", " ").Trim();
    }

    public static string SimplifyString(string? input)
    {
        if (string.IsNullOrEmpty(input)) return "";

        var cleaned = Pipeline.StripSymbols(input);
        var filtered = Pipeline.RemoveStopWords(cleaned);
        return Pipeline.RemoveTrailingWhitespace(filtered);
    }

    public static List<string> GenerateNGrams(string? input, int n)
    {
        List<string> result = new List<string>();
    
        if (string.IsNullOrWhiteSpace(input) || n <= 0) return result;

        string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (words.Length < n) return result;

        for (int i = 0; i <= words.Length - n; i++)
        {
            if (n == 1)
            {
                /// Unigram
                string word = words[i];

                if (word.Length <= 3)
                {
                    continue;
                }

                result.Add(word);
                continue;
            }
            else
            {
                result.Add(string.Join(" ", words, i, n));
            }
        }

        return result;
    }
}
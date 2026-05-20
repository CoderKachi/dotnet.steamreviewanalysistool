
public struct NGramInfo
{
    public NGramInfo(int setFrequency, int setVotesUp, int setLength)
    {
        frequency = setFrequency;
        votesUp = setVotesUp;
        length = setLength;
    }

    public int frequency;
    public int votesUp;
    public int length;
}
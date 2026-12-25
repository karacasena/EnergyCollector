// Normal C# class (not a MonoBehaviour). It is created with "new" in PlayerController.
public class ScoreBoard : IResettable
{
    private int score;
    private int targetScore;
    private string lastItem;

    public int Score
    {
        get { return score; }
        private set
        {
            // Guard: the score can never be negative or higher than the target.
            if (value < 0)
            {
                score = 0;
            }
            else if (value > targetScore)
            {
                score = targetScore;
            }
            else
            {
                score = value;
            }
        }
    }

    public int TargetScore
    {
        get { return targetScore; }
    }

    public string LastItem
    {
        get { return lastItem; }
    }

    public bool IsTargetReached
    {
        get { return score >= targetScore; }
    }

    public ScoreBoard(int targetScore)
    {
        this.targetScore = targetScore;
        ResetState();
    }

    public void Add(Collectible item)
    {
        Score = Score + item.Points;
        lastItem = item.Name;
    }

    public void ResetState()
    {
        Score = 0;
        lastItem = "-";
    }
}

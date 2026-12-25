// Normal C# class (not a MonoBehaviour). It only keeps the data of one item.
public class Collectible
{
    private string name;
    private int points;

    public string Name
    {
        get { return name; }
    }

    public int Points
    {
        get { return points; }
    }

    public Collectible(string name, int points)
    {
        this.name = name;
        this.points = points;
    }
}

namespace TrucoVirtual.Models;

public class Player
{
    public string Name { get; set; } = "";
    public int Score { get; set; }
    public bool FirstTurn { get; set; } = false;

    public List<Card> Hand { get; set; } = new List<Card>();

    public Player(string name)
    {
        Name = name;
        Score = 0;
    }
}

namespace TrucoVirtual.Models;

public class Card
{
    public string Palo { get; set; } = "";
    public int Value { get; set; }
    public int Order { get; set; }

    public Card(string palo, int value, int order)
    {
        Palo = palo;
        Value = value;
        Order = order;
    }
}

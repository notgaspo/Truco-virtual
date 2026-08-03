using System.Reflection.Metadata.Ecma335;

namespace Truco_virtual.Clases
{
    public class Player
    {
        public string Name { get; set; } = "";
        public int Score { get; set; }
        public bool firstTurn { get; set; } = false;

        public List<Card> Hand { get; set; } = new List<Card>();
        public Player(string name)
        {
            Name = name;
            Score = 0;
        }

    }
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

    //esto funciona creando las cartas y despues buscando su valor jerarquico en un diccionario.
    public class Deck
    {
        public Stack<Card> Cards { get; set; } = new Stack<Card>();

        private static readonly string[] Palos = { "Oro", "Copa", "Espada", "Basto" };
        private static readonly int[] Valores = { 1, 2, 3, 4, 5, 6, 7, 10, 11, 12 };

        // jerarquia del truco, de mayor a menor. Palo "" = vale igual en los cuatro palos
        private static readonly Dictionary<(string Palo, int Value), int> Jerarquia = new()
        {
            [("Espada", 1)] = 14,
            [("Basto", 1)] = 13,
            [("Espada", 7)] = 12,
            [("Oro", 7)] = 11,
            [("", 3)] = 10,
            [("", 2)] = 9,
            [("", 1)] = 8,      // anchos falsos: oro y copa
            [("", 12)] = 7,
            [("", 11)] = 6,
            [("", 10)] = 5,
            [("", 7)] = 4,      // 7 de copa y de basto
            [("", 6)] = 3,
            [("", 5)] = 2,
            [("", 4)] = 1,
        };

        public Deck()
        {
            foreach (string palo in Palos)
            {
                foreach (int value in Valores)
                {
                    // busca la carta exacta; si no esta, cae al valor que sirve para todos los palos
                    int order = Jerarquia.TryGetValue((palo, value), out int poder)
                        ? poder
                        : Jerarquia[("", value)];

                    Cards.Push(new Card(palo, value, order));
                }
            }
        }
        public void ShuffleDeck(Deck deck)
        {
            var cartas = Cards.ToArray();
            Random.Shared.Shuffle(cartas);
            Cards = new Stack<Card>(cartas);
        }

        public List<Card> DealHand(Deck deck)
        {
            var hand = new List<Card>();

            // Reparte 3 cartas a cada jugador
            for (int i = 0; i < 3; i++)
            {
                if (Cards.Count > 0)
                {
                    var card = Cards.Pop();
                    hand.Add(card);
                }
            }
            return hand;
        }

    }
}

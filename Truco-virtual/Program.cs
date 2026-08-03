
using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;
using Truco_virtual.Clases;

public class TructoVirtual
{
    private static int PlayRound(Player first, Player second)
    {
        int winner;
        //eleccion de cartas
        var card1 = first.ChooseCard();
        var card2 = second.ChooseCard();
        if (card1.Order > card2.Order) return winner = 1;
        else if (card1.Order < card2.Order) return winner = 2;
        return winner = 0;
    }
    private static void Main(string[] args)
    {
        //inicializo jugadores y mazo
        Player p1 = new Player("Tato");
        Player p2 = new Player("Juan");
        Deck deck = new Deck();
        deck.ShuffleDeck(deck);

        //bucle de juego
        for (int i = 0; p1.Score < 30 && p2.Score < 30; i++)
        {
            //asigno primer turno
            p1.firstTurn = (i % 2 == 0) ? true : false;
            p2.firstTurn = (i % 2 == 0) ? false : true;

            //reparto cartas
            p1.Hand = deck.DealHand(deck);
            p2.Hand = deck.DealHand(deck);

            //juego mano
            for (int j = 0; j < 3; j++)
            {
                int wins1;
                int wins2;
                if (p1.firstTurn)
                {
                    int winner = PlayRound(p1, p2);
                }
                else
                {
                    int winner = PlayRound(p2, p1);
                }
            }//asignar puntos victoria y etc


        }
        ;


    }
}
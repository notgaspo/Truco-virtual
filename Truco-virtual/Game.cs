using TrucoVirtual.Models;

namespace TrucoVirtual;

public class Game
{
    //devuelve 1 si gana card1, 2 si gana card2 y 0 si empatan
    private int CompareCards(Card card1, Card card2)
    {
        int winner;
        if (card1.Order > card2.Order) return winner = 1;
        else if (card1.Order < card2.Order) return winner = 2;
        return winner = 0;
    }

    //Devuelve 1 si gana p1, 2 si gana p2 y 0 si pardan. Toma como parametro cual de los
    //dos va primero.
    private int PlayHand(Player p1, Player p2, int firstPlayer = 1)
    {
        //Safeguard por si ponen cualquier cosa
        if (firstPlayer != 1 & firstPlayer != 2)
        {
            firstPlayer = 1;
        }
        if (firstPlayer == 1)
        {
            var card1 = p1.ChooseCard();
            var card2 = p2.ChooseCard(card1);
            return CompareCards(card1, card2);

        }
        if (firstPlayer == 2)
        {
            var card2 = p2.ChooseCard();
            var card1 = p1.ChooseCard(card2);
            return CompareCards(card1, card2);
        }
        return 0; //esto es cualquier cosa dsps lo soluciono
    }

    //Devuelve el jugador ganador, y toma como parametros el jugador mano, el pie y un mazo.
    public Player PlayRound(Player handPlayer, Player footPlayer, Deck deck)
    {
        deck.ShuffleDeck(deck);
        handPlayer.Hand = deck.DealHand(deck);
        footPlayer.Hand = deck.DealHand(deck);

        //primera mano juega primero el handPlayer (n=1)
        int hand1Win = PlayHand(handPlayer, footPlayer, 1);
        //segunda mano juega el que gano la anterior (si pardan n=1 automatico)
        int hand2Win = PlayHand(handPlayer, footPlayer, hand1Win);
        if (hand1Win == hand2Win)
        {
            switch (hand1Win)
            {
                case 1: return handPlayer;
                case 2: return footPlayer;
            }
        }
        //pardaron 1 y 2, se juega la tercera
        int hand3Win = PlayHand(handPlayer, footPlayer, hand2Win);
        switch (hand3Win)
        {
            case 1: return handPlayer;
            case 2: return footPlayer;
        }
        //si hand3Win sale 0 (pardan) el switch no sucede y se retorna el que gano la 1era.
        switch (hand1Win)
        {
            case 1: return handPlayer;
            case 2: return footPlayer;
        }
        //si hand1 fue empate, el switch no sucede y se devuelve el handPlayer.
        return handPlayer;
    }
}

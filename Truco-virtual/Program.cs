using TrucoVirtual.Models;

namespace TrucoVirtual;

public class TructoVirtual
{
    private static void Main(string[] args)
    {
        //inicializo jugadores y mazo
        Player p1 = new Player("Tato");
        Player p2 = new Player("Juan");


        //bucle de juego
        for (int i = 0; p1.Score < 30 && p2.Score < 30; i++)
        {
            //asigno primer turno
            p1.FirstTurn = (i % 2 == 0) ? true : false;
            p2.FirstTurn = (i % 2 == 0) ? false : true;

            //reparto cartas

            int wins1;
            int wins2;


            //juego mano
            while (wins1 < 3 && wins2 <)
            {
                if (p1.FirstTurn)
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
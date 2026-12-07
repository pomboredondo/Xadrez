using System;
using tabuleiro;
using xadrez;

namespace XadrezConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                PartidaDeXadrez partida = new PartidaDeXadrez();

                while(!partida.Terminada)
                {
                    Console.Clear();
                    Tela.ImprimirTabuleiro(partida.Tabuleiro);
                    Console.WriteLine();

                    Console.Write("Origem: ");
                    PosicaoXadrez origem = Tela.LerPosicaoXadrez();

                    Console.Write("Destino: ");
                    PosicaoXadrez destino = Tela.LerPosicaoXadrez();
                    partida.ExecutarMovimento(origem.ToPosicao(), destino.ToPosicao());
                }
                
            }
            catch(TabuleiroException e)
            {
                Console.WriteLine(e.Message);
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
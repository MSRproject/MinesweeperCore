using System.Drawing;

namespace MinesweeperCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Point FirstClick = new Point(0, 0);

            Board board = new Board(9, 10, 12, FirstClick); // magasság x szélesség

            for (int i = 0; i < board.Undercover.GetLength(0); i++)
            {
                for (int j = 0; j < board.Undercover.GetLength(1); j++)
                {
                    Console.Write((int)board.Undercover[i, j] == -1 ? "%" : (int)board.Undercover[i, j]);
                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}

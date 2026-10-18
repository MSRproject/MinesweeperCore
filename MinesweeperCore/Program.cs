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

            Dig dig = new Dig(board.Status, board.Undercover);

            dig.DigCell(1, 1);

            StatusCycle statusCycle = new StatusCycle(board.Status);

            statusCycle.Cycle(5, 5);
            statusCycle.Cycle(6, 6);
            statusCycle.Cycle(6, 6);
            statusCycle.Cycle(7, 7);
            statusCycle.Cycle(7, 7);
            statusCycle.Cycle(7, 7);
            statusCycle.Cycle(8, 8);
            statusCycle.Cycle(8, 8);
            statusCycle.Cycle(8, 8);
            statusCycle.Cycle(8, 8);

            Console.WriteLine("==== A letakart tábla =====");
            for (int i = 0; i < board.Undercover.GetLength(0); i++)
            {
                for (int j = 0; j < board.Undercover.GetLength(1); j++)
                {
                    Console.Write((int)board.Undercover[i, j] == -1 ? "%" : (int)board.Undercover[i, j]);
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n==== A megjelenített tábla =====");
            for (int i = 0; i < board.Undercover.GetLength(0); i++)
            {
                for (int j = 0; j < board.Undercover.GetLength(1); j++)
                {
                    switch (board.Status[i,j])
                    {
                        case CellStatus.Covered:
                            Console.Write("█"); break;
                        case CellStatus.Uncovered:
                            Console.Write((int)board.Undercover[i, j] == -1 ? "%" : (int)board.Undercover[i, j]); break;
                        case CellStatus.Questioned:
                            Console.Write("?"); break;
                        case CellStatus.Flagged:
                            Console.Write("⚑"); break;
                    }
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }
    }
}

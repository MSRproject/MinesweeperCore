using System.Drawing;

namespace MinesweeperCore
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Point firstClick = new Point(0, 0);

            Board board = new Board(9, 10, 12); // magasság x szélesség
            board.PlaceMines(firstClick, 9165);

            GameOver gameOver = new GameOver(board.Status, board.Undercover);

            Dig dig = new Dig(board.Status, board.Undercover, gameOver);

            dig.DigCell(1, 1);

            StatusCycle statusCycle = new StatusCycle(board.Status, gameOver);

            statusCycle.Cycle(3, 2);

            dig.EasyMine(2, 2);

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
                            Console.Write("!"); break;
                    }
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nA tábla seedje: " + board.Seed);
            Console.WriteLine("Zászlózott mezők száma: " + board.MineCount + " / " +board.FlagCount + " Még " + board.RemainingFlags + " zászló van hátra.");

            Console.ReadKey();
        }
    }
}

using System.Drawing;

namespace MinesweeperCore
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Game game = new Game(9, 10, 12, 9165); // magasság x szélesség

            game.Dig(1, 1);

            game.Cycle(3, 2);

            game.EasyMine(2, 2);

            Console.WriteLine("==== A letakart tábla =====");
            for (int row = 0; row < game.Height; row++)
            {
                for (int column = 0; column < game.Width; column++)
                {
                    Console.Write((int)game.GetCell(row, column) == -1 ? "%" : (int)game.GetCell(row, column));
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n==== A megjelenített tábla =====");
            for (int row = 0; row < game.Height; row++)
            {
                for (int column = 0; column < game.Width; column++)
                {
                    switch (game.Status[row, column])
                    {
                        case CellStatus.Covered:
                            Console.Write("█"); break;
                        case CellStatus.Uncovered:
                            Console.Write((int)game.GetCell(row, column) == -1 ? "%" : (int)game.GetCell(row, column)); break;
                        case CellStatus.Questioned:
                            Console.Write("?"); break;
                        case CellStatus.Flagged:
                            Console.Write("!"); break;
                    }
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nA tábla seedje: " + game.Seed);
            Console.WriteLine("Zászlózott mezők száma: " + game.MineCount + " / " + game.FlagCount + " Még " + game.RemainingFlags + " zászló van hátra.");

            Console.ReadKey();
        }
    }
}

namespace MinesweeperCore
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            string statisticsPath = Path.Combine(AppContext.BaseDirectory, "saves", "statistics.json");
            Game.LoadStatistics(statisticsPath);

            DifficultySettings settings = PredefinedDifficulty.Get(Difficulty.Beginner);
            Game game = new Game(settings.Height, settings.Width, settings.Mines, 9156);

            game.Dig(1, 1);

            game.Cycle(0, 3);

            game.EasyMine(1, 3);

            string savePath = Path.Combine(AppContext.BaseDirectory, "saves", "save1.json");

            game.Save(savePath);
            Console.WriteLine("Mentés kiírva: " + savePath);

            Game loaded = Game.Load(savePath);

            Console.WriteLine("==== A letakart tábla =====");
            for (int row = 0; row < loaded.Height; row++)
            {
                for (int column = 0; column < loaded.Width; column++)
                {
                    Console.Write((int)loaded.GetCell(row, column) == -1 ? "%" : (int)loaded.GetCell(row, column));
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n==== A megjelenített tábla =====");
            for (int row = 0; row < loaded.Height; row++)
            {
                for (int column = 0; column < loaded.Width; column++)
                {
                    switch (loaded.Status[row, column])
                    {
                        case CellStatus.Covered:
                            Console.Write("█"); break;
                        case CellStatus.Uncovered:
                            Console.Write((int)loaded.GetCell(row, column) == -1 ? "%" : (int)loaded.GetCell(row, column)); break;
                        case CellStatus.Questioned:
                            Console.Write("?"); break;
                        case CellStatus.Flagged:
                            Console.Write("!"); break;
                    }
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nA tábla seedje: " + loaded.Seed);
            Console.WriteLine("Zászlózott mezők száma: " + loaded.MineCount + " / " + loaded.FlagCount + " Még " + loaded.RemainingFlags + " zászló van hátra.");

            game.SaveStatistics(statisticsPath);

            Console.ReadKey();
        }
    }
}

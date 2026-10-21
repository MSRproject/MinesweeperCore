namespace MinesweeperCore
{
    /// <summary>
    /// Előre megadott nehézségi szintek
    /// </summary>
    public enum Difficulty
    {
        Beginner,
        Intermediate,
        Expert
    }

    /// <summary>
    /// tulajdonságok amikből áll egy nehézségi szint
    /// </summary>
    public readonly struct DifficultySettings
    {
        /// <summary>
        /// Tábla magassága
        /// </summary>
        public int Height { get; }

        /// <summary>
        /// Tábla szélessége
        /// </summary>
        public int Width { get; }

        /// <summary>
        /// Aknák száma
        /// </summary>
        public int Mines { get; }

        /// <summary>
        /// Nehézségi adatok létrehozása
        /// </summary>
        /// <param name="height">Magasság</param>
        /// <param name="width">Szélesség</param>
        /// <param name="mines">Aknák száma</param>
        public DifficultySettings(int height, int width, int mines)
        {
            Height = height;
            Width = width;
            Mines = mines;
        }
    }

    /// <summary>
    /// Előre megadott nehézségi szintek
    /// </summary>
    public static class PredefinedDifficulty
    {
        /// <summary>
        /// Adott nehézség adatainak lekérése
        /// </summary>
        /// <param name="difficulty">A nehézségi szint</param>
        /// <returns>A szinthez tartozó táblaadatok</returns>
        public static DifficultySettings Get(Difficulty difficulty) => difficulty switch
        {
            Difficulty.Beginner => new DifficultySettings(9, 9, 10),
            Difficulty.Intermediate => new DifficultySettings(16, 16, 40),
            Difficulty.Expert => new DifficultySettings(16, 30, 99),
            _ => throw new ArgumentOutOfRangeException(nameof(difficulty))
        };
    }
}

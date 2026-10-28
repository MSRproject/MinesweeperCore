namespace MinesweeperCore
{
    /// <summary>
    /// Játék mentendő adatai JSON-ba
    /// </summary>
    internal class SaveGameData
    {
        /// <summary>
        /// Tábla magassága
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// Tábla szélessége
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// Aknák száma
        /// </summary>
        public int Mines { get; set; }

        /// <summary>
        /// A randomgenerátor seedje
        /// </summary>
        public int? Seed { get; set; }

        /// <summary>
        /// Aknák lettek-e generálva
        /// </summary>
        public bool MinesGenerated { get; set; }

        /// <summary>
        /// Eltelt idő másodpercben
        /// </summary>
        public double TimerSeconds { get; set; }

        /// <summary>
        /// A látható réteg: fedett, zászlós, kérdőjelezett, felfedett mezők
        /// </summary>
        public int[][] Status { get; set; }

        /// <summary>
        /// A letakart réteg: aknák és számok
        /// </summary>
        public int[][] Undercover { get; set; }
    }
}

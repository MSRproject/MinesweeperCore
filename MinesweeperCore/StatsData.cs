namespace MinesweeperCore
{
    public class StatsData
    {
        /// <summary>
        /// Játszott játékok
        /// </summary>
        public int PlayedGames { get; set; }

        /// <summary>
        /// Megnyert játékok
        /// </summary>
        public int WinnedGames { get; set; }

        /// <summary>
        /// Nyerési arány
        /// </summary>
        public int WinPercentage { get; set; }

        /// <summary>
        /// Az öt legjobb győzelmi idő
        /// </summary>
        public List<BestWinTime> BestWinTimes { get; set; } = new();

        /// <summary>
        /// Leghosszabb győzelemsorozat
        /// </summary>
        public int LongestWinStreak { get; set; }

        /// <summary>
        /// Leghosszabb vereségsorozat
        /// </summary>
        public int LongestLoseStreak { get; set; }

        /// <summary>
        /// Jelenlegi sorozat
        /// </summary>
        public int CurrentStreak { get; set; }
    }

    /// <summary>
    /// Nyerési idő és dátum
    /// </summary>
    public class BestWinTime
    {
        /// <summary>
        /// Nyerési idő
        /// </summary>
        public double TimeSeconds { get; set; }

        /// <summary>
        /// Nyerés dátuma
        /// </summary>
        public DateTime Date { get; set; }
    }
}

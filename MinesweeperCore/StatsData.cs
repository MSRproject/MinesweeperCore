using System;
using System.Collections.Generic;
using System.Text;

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
}

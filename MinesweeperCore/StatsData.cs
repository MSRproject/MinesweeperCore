/*

- Copyright (C) 2026-2027 vgeri108
- 
- This file is part of MinesweeperCore.
- 
- MinesweeperCore is free software: you can redistribute it and/or modify
- it under the terms of the GNU General Public License as published by
- the Free Software Foundation, version 3 only.
- 
- MinesweeperCore is distributed in the hope that it will be useful,
- but WITHOUT ANY WARRANTY; without even the implied warranty of
- MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
- See the GNU General Public License for more details.
- 
- You should have received a copy of the GNU General Public License
- along with MinesweeperCore. If not, see [https://www.gnu.org/licenses/](https://www.gnu.org/licenses/).
*/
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

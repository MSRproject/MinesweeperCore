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

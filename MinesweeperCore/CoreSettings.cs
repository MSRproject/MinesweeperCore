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
using System;
using System.Collections.Generic;
using System.Text;

namespace MinesweeperCore
{
    /// <summary>
    /// Minesweeper Core beállítások. Egyes értékek óvatlan módosításától a játék súlyos hibákba ütközhet!
    /// </summary>
    public class CoreSettings
    {
        // ----- Biztonságosan módosítható -----

        /// <summary>
        /// Biztonságos pályagenerálás. Ha be van kapcsolva az első kattintás alatt üres terület lesz.
        /// </summary>
        public static bool SafeStart = true;

        // ----- Csak annak aki tudja mit csinál -----

        /// <summary>
        /// Minimum magasság ami lehet a táblának
        /// </summary>
        public static int MinHeight = 9;
        
        /// <summary>
        /// Maximum magasság ami lehet a táblának
        /// </summary>
        public static int MaxHeight = 24;

        /// <summary>
        /// Minimum szélesség ami lehet a táblának
        /// </summary>
        public static int MinWidth = 9;

        /// <summary>
        /// Maximum szélesség ami lehet a táblának
        /// </summary>
        public static int MaxWidth = 30;

        /// <summary>
        /// Minimum aknák száma, aminek legalább kell lennie a táblán
        /// </summary>
        public static int MinMines = 0;

        /// <summary>
        /// Maximum aknák száma százalékban, vagyis a pálya hány százaléka lehet akna
        /// </summary>
        public static double MaxMinesPercent = 80;
    }
}

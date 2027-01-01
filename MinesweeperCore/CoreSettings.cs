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
    }
}

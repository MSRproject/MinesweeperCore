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

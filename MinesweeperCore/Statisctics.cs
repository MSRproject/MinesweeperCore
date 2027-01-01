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
    /// Statisztikák kezelése
    /// </summary>
    public class Statistics
    {
        private static Dictionary<string, StatsData> _statistics = new();

        /// <summary>
        /// A mentett statisztikákhoz tartozó nehézségazonosítók lekérése.
        /// </summary>
        /// <returns>A statisztikák azonosítóinak listája.</returns>
        public static List<string> GetIds() => new(_statistics.Keys);

        /// <summary>
        /// Statisztikák lekérése egy adott nehézségű pályához
        /// </summary>
        /// <param name="id">Pálya nehézségének azonosítója</param>
        /// <returns></returns>
        public static StatsData Get(string id)
        {
            if (!_statistics.TryGetValue(id, out StatsData? stats))
            {
                stats = new StatsData();
                _statistics[id] = stats;
            }

            return stats;
        }

        /// <summary>
        /// Egy pálya statisztikájának törlése.
        /// </summary>
        /// <param name="id">A pálya azonosítója</param>
        public static void Delete(string id)
        {
            _statistics.Remove(id);
        }

        /// <summary>
        /// Statisztikák mentése fájlba
        /// </summary>
        /// <param name="path">Mentés elérési útja</param>
        public static void Save(string path)
        {
            new StatManager(path).Save(_statistics);
        }

        /// <summary>
        /// Statisztikák betöltése fájlból
        /// </summary>
        /// <param name="path">Mentés elérési útja</param>
        public static void Load(string path)
        {
            _statistics = new StatManager(path).Load();
        }
    }
}

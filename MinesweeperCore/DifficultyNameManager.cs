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
using System.Text.Json;

namespace MinesweeperCore
{
    /// <summary>
    /// Egyedi nehézségek nevének mentése és lekérdezése.
    /// </summary>
    public class DifficultyNameManager
    {
        private readonly string _path;
        private readonly Dictionary<string, string> _names;

        /// <summary>
        /// Nehézségekhez tartozó nevek kezelése
        /// </summary>
        /// <param name="path">Név json konfiguráció elérési út</param>
        public DifficultyNameManager(string path)
        {
            _path = path;
            _names = new Dictionary<string, string>();

            if (File.Exists(path))
            {
                Dictionary<string, string>? loadedNames =
                    JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path));

                if (loadedNames != null) _names = loadedNames;
            }
        }

        /// <summary>
        /// Nehézség nevének lekérése
        /// </summary>
        /// <param name="settings">A lekérdezett nehézség adatai</param>
        /// <returns>Nehézséghez társított név, ha nins akkor azonosíttó</returns>
        public string GetName(DifficultySettings settings)
        {
            foreach (Difficulty difficulty in Enum.GetValues<Difficulty>())
            {
                DifficultySettings predefined = PredefinedDifficulty.Get(difficulty);
                if (Matches(predefined, settings)) return difficulty.ToString();
            }

            string id = GetId(settings);
            if (_names.ContainsKey(id)) return _names[id];

            return id;
        }

        /// <summary>
        /// Egyedi nehézség nevének elmentése, a beépítetteké nem módosítható
        /// </summary>
        /// <param name="settings">Elnevezendő nehézség adatai</param>
        /// <param name="name">Nehézség megjelenítési új neve</param>
        /// <returns>
        /// Igaz: A mentés sikeres.
        /// Hamis: Mentés sikertelen, mert az adott nehézség beépített és nem nevezhető át
        /// </returns>
        public bool SaveName(DifficultySettings settings, string name)
        {
            foreach (Difficulty difficulty in Enum.GetValues<Difficulty>())
            {
                if (Matches(PredefinedDifficulty.Get(difficulty), settings)) return false;
            }

            _names[GetId(settings)] = name;
            string? directory = Path.GetDirectoryName(_path);
            if (directory != null && directory != string.Empty) Directory.CreateDirectory(directory);
            File.WriteAllText(_path, JsonSerializer.Serialize(_names, new JsonSerializerOptions { WriteIndented = true }));
            return true;
        }

        private static string GetId(DifficultySettings settings)
        {
            return $"{settings.Height}_{settings.Width}_{settings.Mines}";
        }

        private static bool Matches(DifficultySettings first, DifficultySettings second)
        {
            return first.Height == second.Height
                && first.Width == second.Width
                && first.Mines == second.Mines;
        }
    }
}

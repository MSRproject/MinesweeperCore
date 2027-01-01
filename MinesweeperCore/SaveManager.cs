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
using System.Text.Encodings.Web;

namespace MinesweeperCore
{
    /// <summary>
    /// Játék mentése és betöltése JSON-nal
    /// </summary>
    internal class SaveManager
    {
        private readonly string _path;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true, // tördelés
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // ékezetes betúk támogatása
        };

        /// <summary>
        /// Mentéskezelő
        /// </summary>
        /// <param name="path">A mentés fájl helye</param>
        public SaveManager(string path)
        {
            _path = path;
        }

        /// <summary>
        /// Játékállapot kiírása
        /// </summary>
        /// <param name="data">Mentendő adatok</param>
        public void Save(SaveGameData data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!); // ha a mappa nem létezik, akokr létre lesz hozva
            string json = JsonSerializer.Serialize(data, _jsonOptions);
            File.WriteAllText(_path, json);
        }

        /// <summary>
        /// Játékállapot beolvasása
        /// </summary>
        /// <returns>Mentett adatok</returns>
        public SaveGameData Load()
        {
            string json = File.ReadAllText(_path);
            SaveGameData? data = JsonSerializer.Deserialize<SaveGameData>(json, _jsonOptions);

            if (data == null) throw new InvalidDataException("Hiba a fájl olvasása közben.");

            return data;
        }
    }
}

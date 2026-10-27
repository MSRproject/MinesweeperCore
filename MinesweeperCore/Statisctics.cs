namespace MinesweeperCore
{
    /// <summary>
    /// Statisztikák kezelése
    /// </summary>
    public class Statistics
    {
        private static Dictionary<string, StatsData> _statistics = new();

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

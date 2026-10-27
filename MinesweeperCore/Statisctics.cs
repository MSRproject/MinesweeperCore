namespace MinesweeperCore
{
    public class Statistics
    {
        private static Dictionary<string, StatsData> _statistics = new();

        public static StatsData Get(string id)
        {
            if (!_statistics.TryGetValue(id, out StatsData? stats))
            {
                stats = new StatsData();
                _statistics[id] = stats;
            }

            return stats;
        }

        public static void Save(string path)
        {
            new StatManager(path).Save(_statistics);
        }

        public static void Load(string path)
        {
            _statistics = new StatManager(path).Load();
        }
    }
}

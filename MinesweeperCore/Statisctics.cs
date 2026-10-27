namespace MinesweeperCore
{
    public class Statistics
    {
        private static readonly Dictionary<string, StatsData> _statistics = new();

        public static StatsData Get(string id)
        {
            if (!_statistics.TryGetValue(id, out StatsData? stats))
            {
                stats = new StatsData();
                _statistics[id] = stats;
            }

            return stats;
        }
    }
}

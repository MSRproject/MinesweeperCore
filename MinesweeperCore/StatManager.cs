using System.Text.Json;
using System.Text.Encodings.Web;

namespace MinesweeperCore
{
    internal class StatManager
    {
        private readonly string _path;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public StatManager(string path)
        {
            _path = path;
        }

        public void Save(Dictionary<string, StatsData> data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            string json = JsonSerializer.Serialize(data, _jsonOptions);
            File.WriteAllText(_path, json);
        }

        public Dictionary<string, StatsData> Load()
        {
            string json = File.ReadAllText(_path);
            Dictionary<string, StatsData>? data = JsonSerializer.Deserialize<Dictionary<string, StatsData>>(json, _jsonOptions);

            if (data == null) throw new InvalidDataException("Hiba a fájl olvasása közben.");

            return data;
        }
    }
}

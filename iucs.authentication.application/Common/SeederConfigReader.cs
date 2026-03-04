using System.Text.Json;

namespace iucs.attendance.application.Common
{
    public static class SeederConfigReader
    {
        public static SeederConfig Read(string path)
        {
            if (!File.Exists(path))
                return new SeederConfig { RunSeeder = false };

            var json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<SeederConfig>(json);
        }

        public static void MarkSeederComplete(string path)
        {
            var config = new SeederConfig
            {
                RunSeeder = false
            };

            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(path, json);
        }
    }
}
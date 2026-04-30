using System.Text.Json;
using System.Text.RegularExpressions;

namespace SaksitTest.Server.Services
{
    public static class Helpers
    {
        public static void CreateFile(object data, string directory, string fileName)
        {
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(data, jsonOptions);
            var filePath = Path.Combine(directory, fileName);
            File.WriteAllText(filePath, json);
        }

        public static string ToLower(string value)
        {
            // เปลี่ยนเป็น lower_case และแทนที่ space ด้วย _  
            var lower = value.ToLowerInvariant();
            var replaced = Regex.Replace(lower, @"\s+", "_");
            return replaced;
        }

        public static string RemoveExtension(string fileName)
        {
            return Path.GetFileNameWithoutExtension(fileName);
        }
    }
}

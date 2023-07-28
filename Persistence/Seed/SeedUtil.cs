using System.Text.Json;

namespace Persistence.Seed
{
    public static class SeedUtil
    {
        public static List<Dictionary<string, string>> GetUsers()
        {
            string dbContextDirectory = Path.GetDirectoryName(
                System.Reflection.Assembly.GetExecutingAssembly().Location
            );

            string usersJson = Path.GetFullPath(
                Path.Combine(dbContextDirectory!, @"../../../Seed/users.json")
            );

            string jsonData = File.ReadAllText(usersJson);

            return JsonSerializer.Deserialize<List<Dictionary<string, string>>>(jsonData);
        }
    }
}

using System.IO;
using System.Text.Json;
using LevelUp.Domain;

namespace LevelUp.Services;

public class SaveService
{
    private string filePath;

    public SaveService(string username = "default")
    {
        
        filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            $"playerdata_{username}.json");
    }

    public void Save(PlayerData data)
    {
        try
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fel vid sparning: {ex.Message}");
        }
    }

    public PlayerData Load()
    {
        try
        {
            if (!File.Exists(filePath))
                return new PlayerData();

            var json = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<PlayerData>(json);

            if (data?.DailyQuest != null && data.DailyQuest.RewardXP < 100)
                data.DailyQuest = new QuestService().GenerateDailyQuest();

            return data ?? new PlayerData();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fel vid laddning: {ex.Message}");
            return new PlayerData();
        }
    }

    public void Reset()
    {
        if (File.Exists(filePath))
            File.Delete(filePath);
    }
}
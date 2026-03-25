using LevelUp.Domain.Models;
using System.Text.Json;

namespace LevelUp.Services;

public class AvatarService
{
    private string _filePath;
    private static Avatar _avatar = new();

    public AvatarService(string username = "default")
    {
       
        _filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            $"avatar_{username}.json");

        LoadAvatar();
    }

    public Avatar GetAvatar() => _avatar;

    public void SaveAvatar(Avatar avatar)
    {
        _avatar = avatar;

        try
        {
            var json = JsonSerializer.Serialize(avatar);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving avatar: {ex.Message}");
        }
    }

    private void LoadAvatar()
    {
        try
        {
            if (!File.Exists(_filePath))
                return;

            var json = File.ReadAllText(_filePath);
            _avatar = JsonSerializer.Deserialize<Avatar>(json) ?? new Avatar();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading avatar: {ex.Message}");
        }
    }
}
using System.Text.Json;

namespace LevelUp.Services;

public class AuthService
{


    // Singleton
    private static readonly AuthService _instance = new();
    public static AuthService Instance => _instance;

    private readonly string _filePath =
        Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData), "users.json");

    private Dictionary<string, string> _users = new();

    private AuthService()
    {
        LoadUsers();
    }

    public bool Login(string username, string password)
    {
        if (_users.TryGetValue(username.ToLower(), out var savedPassword))
            return savedPassword == HashPassword(password);
        return false;
    }

    public bool Register(string username, string password)
    {
        if (_users.ContainsKey(username.ToLower()))
            return false;

        _users[username.ToLower()] = HashPassword(password);
        SaveUsers();
        return true;
    }

    public bool ChangeUsername(string currentUsername, string newUsername)
    {
        if (_users.ContainsKey(newUsername.ToLower()))
            return false;

        if (!_users.TryGetValue(currentUsername.ToLower(), out var password))
            return false;

        _users.Remove(currentUsername.ToLower());
        _users[newUsername.ToLower()] = password;
        SaveUsers();
        return true;
    }

    public bool ChangePassword(string username, string oldPassword, string newPassword)
    {
        if (!_users.TryGetValue(username.ToLower(), out var savedPassword))
            return false;

        if (savedPassword != HashPassword(oldPassword))
            return false;

        _users[username.ToLower()] = HashPassword(newPassword);
        SaveUsers();
        return true;
    }

    public void DeleteAccount(string username)
    {
        _users.Remove(username.ToLower());
        SaveUsers();
    }

    public bool UserExists() => _users.Count > 0;

    // Hashing för säkerhet
    private string HashPassword(string password)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    private void LoadUsers()
    {
        if (!File.Exists(_filePath))
            return;
        var json = File.ReadAllText(_filePath);
        _users = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new();
    }

    private void SaveUsers()
    {
        var json = JsonSerializer.Serialize(_users);
        File.WriteAllText(_filePath, json);
    }
}
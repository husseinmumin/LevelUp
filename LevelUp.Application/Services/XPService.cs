using LevelUp.Domain;

namespace LevelUp.Services;

public class XpService
{
    private static readonly XpService _instance = new();
    public static XpService Instance => _instance;

    private static PlayerData _player = new();
    private static string _username = "default";

    public PlayerData GetPlayer() => _player;

    public void SyncPlayer(PlayerData loaded, string username = "default")
    {
        _player = loaded;
        _username = username;
        _player.Username = username;
    }

    
    public bool AddXP(int amount)
    {
        int levelBefore = _player.Level;
        _player.AddXP(amount);
        return _player.Level > levelBefore;
    }

    public double GetXPProgress()
    {
        int required = RequiredXPForLevel(_player.Level);
        return (double)_player.XP / required;
    }

    public int GetCurrentXP() => _player.XP;
    public int GetCurrentLevel() => _player.Level;
    public int GetRequiredXP() => RequiredXPForLevel(_player.Level);

    private int RequiredXPForLevel(int level)
    {
        return 100 * (int)Math.Pow(2, level - 1);
    }
}
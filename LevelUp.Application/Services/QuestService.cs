using LevelUp.Domain.Models;

namespace LevelUp.Services;

public class QuestService
{
    public DailyQuest GenerateDailyQuest()
    {
        return new DailyQuest
        {
            Pushups = 10,
            Situps = 10,
            Squats = 10,
            RunDistance = 1000,
            RewardXP = 150,    
            IsCompleted = false
        };
    }

    public void CompleteDaily(DailyQuest quest)
    {
        quest.IsCompleted = true;
        quest.IncreaseDifficulty();
    }

    
    public Quest CreateQuest(string title, string description, QuestDifficulty difficulty)
    {
        int xp = difficulty switch
        {
            QuestDifficulty.Easy => 25,
            QuestDifficulty.Medium => 35,
            QuestDifficulty.Hard => 50,
            _ => 25
        };

        return new Quest
        {
            Title = title,
            Description = description,
            RewardXP = xp,
            IsCompleted = false
        };
    }

    public void CompleteQuest(Quest quest)
    {
        quest.IsCompleted = true;
    }

    public List<Quest> GetQuests() => new();
}

public enum QuestDifficulty
{
    Easy,
    Medium,
    Hard
}
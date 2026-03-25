using System;
using System.Collections.Generic;
using LevelUp.Domain.Models;

namespace LevelUp.Domain;

public class PlayerData
{
    public string Username { get; set; } = "default";
    public int XP { get; set; }
    public int Level { get; set; }
    public Avatar Avatar { get; set; }
    public List<Quest> ActiveQuests { get; set; } = new();
    public List<Quest> CompletedQuests { get; set; } = new();
    public DailyQuest DailyQuest { get; set; }
    public List<Quest> Quests { get; set; } = new();
    public DateTime? LastDailyQuestDate { get; set; }

    public PlayerData()
    {
        XP = 0;
        Level = 1;
    }

    public bool CanCompleteDailyToday()
    {
        if (LastDailyQuestDate == null)
            return true;

        bool canComplete = LastDailyQuestDate.Value < DateTime.Now.AddSeconds(-10);

        if (canComplete && DailyQuest != null)
            DailyQuest.IsCompleted = false;

        return canComplete;
    }

    
    public TimeSpan TimeUntilNextDaily()
    {
        if (LastDailyQuestDate == null)
            return TimeSpan.Zero;

        var nextTime = LastDailyQuestDate.Value.AddSeconds(10);
        var remaining = nextTime - DateTime.Now;
        return remaining < TimeSpan.Zero ? TimeSpan.Zero : remaining;
    }

    public void SetLastDailyDate(DateTime date)
    {
        LastDailyQuestDate = date;
    }

    private int RequiredXPForLevel(int level)
    {
        return 100 * (int)Math.Pow(2, level - 1);
    }

    public void AddXP(int amount)
    {
        XP += amount;
        while (XP >= RequiredXPForLevel(Level))
        {
            XP -= RequiredXPForLevel(Level);
            Level++;
        }
    }

    public bool DailyQuestCompleted()
    {
        return DailyQuest != null && DailyQuest.IsCompleted;
    }

    public void FailDailyQuest()
    {
        int penalty = (int)(XP * 0.10);
        XP -= penalty;
        if (XP < 0)
            XP = 0;
    }

    public void ResetDailyQuest()
    {
        if (DailyQuest != null)
            DailyQuest.IsCompleted = false;
    }
}
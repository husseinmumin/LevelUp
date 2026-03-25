using System.Collections.ObjectModel;
using System.ComponentModel;
using LevelUp.Domain;
using LevelUp.Domain.Models;
using LevelUp.Services;

namespace LevelUp.ViewModels;

public class QuestMenuViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;
    public event Action OnXPChanged;

    public ObservableCollection<Quest> Quests { get; set; }
    public DailyQuest DailyQuest { get; set; }
    public string NewQuestTitle { get; set; }
    public string NewQuestDescription { get; set; }

    public int XP => _xpService.GetCurrentXP();
    public int Level => _xpService.GetCurrentLevel();
    public int PreviousLevel { get; set; }

    public double RunDistanceKm => _xpService.GetPlayer().DailyQuest?.RunDistance / 1000.0 ?? 0;

    public bool DailyQuestAvailable =>
        DailyQuest != null &&
        !DailyQuest.IsCompleted &&
        _xpService.GetPlayer().CanCompleteDailyToday();

    public bool TimerVisible => DailyQuest != null && DailyQuest.IsCompleted;
    public string CountdownText { get; private set; } = "00";

    private IDispatcherTimer _timer;
    private readonly QuestService _questService;
    private readonly SaveService _saveService;
    private static readonly XpService _xpService = XpService.Instance;

    public QuestMenuViewModel(PlayerData player, QuestService questService, string username = "default")
    {
        _saveService = new SaveService(username);
        _questService = questService;

        
        var p = _xpService.GetPlayer();
        Quests = new ObservableCollection<Quest>(p.Quests);

        if (p.DailyQuest == null)
            p.DailyQuest = _questService.GenerateDailyQuest();

        if (p.CanCompleteDailyToday() && p.DailyQuest != null)
            p.DailyQuest.IsCompleted = false;

        DailyQuest = p.DailyQuest;
        PreviousLevel = _xpService.GetCurrentLevel();

        if (DailyQuest != null && DailyQuest.IsCompleted)
            StartCountdown();
    }

    public void AddQuest(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
            return;

        var quest = new Quest
        {
            Title = title,
            Description = description,
            RewardXP = 35,
            IsCompleted = false
        };

        var p = _xpService.GetPlayer();
        Quests.Add(quest);
        p.Quests.Add(quest);
        Save();
    }

    public Task CompleteQuest(Quest quest)
    {
        _questService.CompleteQuest(quest);
        _xpService.AddXP(quest.RewardXP);

        var p = _xpService.GetPlayer();
        Quests.Remove(quest);
        p.Quests.Remove(quest);

        OnPropertyChanged(nameof(XP));
        OnPropertyChanged(nameof(Level));
        OnXPChanged?.Invoke();

        Save();
        return Task.CompletedTask;
    }

    public void DeleteQuest(Quest quest)
    {
        var p = _xpService.GetPlayer();
        Quests.Remove(quest);
        p.Quests.Remove(quest);
        Save();
    }

    public Task CompleteDailyQuest()
    {
        var p = _xpService.GetPlayer();
        DailyQuest = p.DailyQuest;

        if (DailyQuest == null || DailyQuest.IsCompleted)
            return Task.CompletedTask;

        _questService.CompleteDaily(DailyQuest);
        p.SetLastDailyDate(DateTime.Now);
        _xpService.AddXP(DailyQuest.RewardXP);

        OnPropertyChanged(nameof(XP));
        OnPropertyChanged(nameof(Level));
        OnPropertyChanged(nameof(DailyQuestAvailable));
        OnPropertyChanged(nameof(TimerVisible));
        OnXPChanged?.Invoke();

        StartCountdown();
        Save();
        return Task.CompletedTask;
    }

    void StartCountdown()
    {
        _timer?.Stop();
        _timer = Application.Current.Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (s, e) =>
        {
            var p = _xpService.GetPlayer();
            var remaining = p.TimeUntilNextDaily();

            if (remaining <= TimeSpan.Zero)
            {
                CountdownText = "00";
                _timer.Stop();
                if (DailyQuest != null)
                    DailyQuest.IsCompleted = false;
                OnPropertyChanged(nameof(TimerVisible));
                OnPropertyChanged(nameof(DailyQuestAvailable));
                OnPropertyChanged(nameof(CountdownText));
            }
            else
            {
                CountdownText = ((int)remaining.TotalSeconds).ToString();
            }

            OnPropertyChanged(nameof(CountdownText));
        };
        _timer.Start();
    }

    void Save() => _saveService.Save(_xpService.GetPlayer());

    void OnPropertyChanged(string property) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
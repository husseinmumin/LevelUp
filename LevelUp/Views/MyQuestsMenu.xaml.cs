using LevelUp.Domain.Models;
using LevelUp.Services;
using LevelUp.Domain;
using System.Collections.ObjectModel;

namespace LevelUp.Views;

public partial class MyQuestsMenu : ContentPage
{
    private readonly QuestService _questService = new();
    private readonly SaveService _saveService;
    private readonly XpService _xpService = XpService.Instance;
    private ObservableCollection<Quest> _quests;
    private PlayerData _player;

    public MyQuestsMenu(string username = "default")
    {
        InitializeComponent();

        
        _saveService = new SaveService(username);
        _player = _saveService.Load();
        _xpService.SyncPlayer(_player);

        _quests = new ObservableCollection<Quest>(_player.Quests);
        QuestsCollection.ItemsSource = _quests;
    }

    private void OnAddQuestClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
            return;

        var quest = new Quest
        {
            Title = TitleEntry.Text,
            Description = DescriptionEntry.Text ?? "",
            RewardXP = 35,
            IsCompleted = false
        };

        _quests.Add(quest);
        _player.Quests.Add(quest);
        _saveService.Save(_player);

        TitleEntry.Text = string.Empty;
        DescriptionEntry.Text = string.Empty;
    }

    private void OnCompleteClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var quest = (Quest)button.BindingContext;

        _questService.CompleteQuest(quest);
        _xpService.AddXP(quest.RewardXP);

        _quests.Remove(quest);
        _player.Quests.Remove(quest);
        _saveService.Save(_player);
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var quest = (Quest)button.BindingContext;

        _quests.Remove(quest);
        _player.Quests.Remove(quest);
        _saveService.Save(_player);
    }
}
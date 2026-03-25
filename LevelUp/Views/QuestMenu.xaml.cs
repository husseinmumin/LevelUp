using LevelUp.ViewModels;
using LevelUp.Domain.Models;
using LevelUp.Services;
using LevelUp.Domain;

namespace LevelUp.Views;

public partial class QuestMenu : ContentPage
{
    private readonly QuestMenuViewModel _viewModel;

    // Observer
    public event Action<bool, int> OnXPUpdated;

    public QuestMenu(string username = "default")
    {
        InitializeComponent();

        
        var saveService = new SaveService(username);
        var data = saveService.Load();
        data.Username = username;

        
        XpService.Instance.SyncPlayer(data);

        
        _viewModel = new QuestMenuViewModel(
            data,
            new QuestService(),
            username
        );

        BindingContext = _viewModel;

        _viewModel.OnXPChanged += () =>
        {
            bool leveledUp = _viewModel.Level > _viewModel.PreviousLevel;
            OnXPUpdated?.Invoke(leveledUp, _viewModel.Level);
            _viewModel.PreviousLevel = _viewModel.Level;
        };
    }

    private async void OnDailyCompleteClicked(object sender, EventArgs e)
    {
        await _viewModel.CompleteDailyQuest();
    }
}

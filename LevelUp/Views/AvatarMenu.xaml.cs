using LevelUp.Services;

namespace LevelUp.Views;

public partial class AvatarMenu : ContentPage
{
    // Subscriber 
    private AvatarService _avatarService;
    private AvatarDrawable _drawable = new();
    private readonly string _username;
    private readonly SaveService _saveService;
    private bool _isFirstAppearing = true;

    public AvatarMenu(string username = "")
    {
        InitializeComponent();
        _username = username;
        _saveService = new SaveService(username);

       
        _avatarService = new AvatarService(username);
        XpService.Instance.SyncPlayer(_saveService.Load(), username);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        
        if (_isFirstAppearing)
        {
            _isFirstAppearing = false;
            XpService.Instance.SyncPlayer(_saveService.Load(), _username);
        }

        var avatar = _avatarService.GetAvatar();
        _drawable.Avatar = avatar;
        AvatarView.Drawable = _drawable;
        AvatarView.Invalidate();

        UsernameLabel.Text = _username.ToUpper();
        UpdateXPBar(animate: false);
    }

    void UpdateXPBar(bool animate = true)
    {
        var xp = XpService.Instance;
        var player = xp.GetPlayer();
        int required = xp.GetRequiredXP();

        LevelLabel.Text = $"Level {player.Level}";
        XPLabel.Text = $"{player.XP} / {required} XP";

        double progress = xp.GetXPProgress();
        double maxWidth = DeviceDisplay.MainDisplayInfo.Width
                           / DeviceDisplay.MainDisplayInfo.Density - 48;
        double targetWidth = Math.Max(0, progress * maxWidth);

        if (animate)
        {
            XPBar.Animate("xpfill",
                new Animation(v => XPBar.WidthRequest = v, XPBar.WidthRequest, targetWidth),
                length: 600, easing: Easing.CubicOut);
        }
        else
        {
            XPBar.WidthRequest = targetWidth;
        }
    }

    public async Task ShowLevelUpAnimation(int newLevel)
    {
        LevelUpSubtitle.Text = $"Level {newLevel}";
        LevelUpOverlay.IsVisible = true;

        await Task.WhenAll(
            GlowCircle.FadeTo(0.4, 400),
            LevelUpTitle.FadeTo(1, 400),
            LevelUpSubtitle.FadeTo(1, 500)
        );

        await GlowCircle.ScaleTo(1.3, 300, Easing.CubicOut);
        await GlowCircle.ScaleTo(1.0, 300, Easing.CubicIn);
        await GlowCircle.ScaleTo(1.2, 200, Easing.CubicOut);
        await GlowCircle.ScaleTo(1.0, 200, Easing.CubicIn);

        await Task.Delay(1000);

        await Task.WhenAll(
            LevelUpOverlay.FadeTo(0, 500),
            LevelUpTitle.FadeTo(0, 400),
            LevelUpSubtitle.FadeTo(0, 400)
        );

        LevelUpOverlay.IsVisible = false;
        LevelUpOverlay.Opacity = 1;
        GlowCircle.Scale = 1;
        GlowCircle.Opacity = 0;
    }

    private async void OnQuestClicked(object sender, EventArgs e)
    {
        var questMenu = new QuestMenu(_username);

        questMenu.OnXPUpdated += async (leveledUp, newLevel) =>
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                UpdateXPBar(animate: true);
            });

            if (leveledUp)
                await ShowLevelUpAnimation(newLevel);
        };

        await Navigation.PushAsync(questMenu);
    }

    private async void OnMyQuestsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MyQuestsMenu(_username));
    }

    private async void OnProfilClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AvatarCreator(_username));
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage(_username));
    }
}
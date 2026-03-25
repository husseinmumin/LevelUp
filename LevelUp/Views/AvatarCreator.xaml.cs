using LevelUp.ViewModels;

namespace LevelUp.Views;

public partial class AvatarCreator : ContentPage
{
    public AvatarCreator(string username = "default")
    {
        InitializeComponent();

        
        BindingContext = new AvatarCreatorViewModel(username);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        
        if (BindingContext is AvatarCreatorViewModel vm)
        {
            vm.OnRefresh = () =>
            {
                AvatarView.Invalidate();
            };
        }
    }
}
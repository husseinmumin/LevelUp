using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LevelUp.Services;
using LevelUp.Domain.Models;

namespace LevelUp.ViewModels;

public partial class AvatarCreatorViewModel : ObservableObject
{
    // Action 
    public Action? OnRefresh { get; set; }

    private AvatarService avatarService;

    [ObservableProperty]
    private Avatar avatar = new Avatar();

    [ObservableProperty]
    private AvatarDrawable drawable = new AvatarDrawable();

    
    public AvatarCreatorViewModel() : this("default")
    {
    }

    public AvatarCreatorViewModel(string username = "default")
    {
        
        avatarService = new AvatarService(username);
        Avatar = avatarService.GetAvatar();
        Drawable.Avatar = Avatar;
    }

    
    partial void OnAvatarChanged(Avatar value)
    {
        Drawable.Avatar = value;
    }

    
    [RelayCommand]
    async Task SaveAvatar()
    {
        avatarService.SaveAvatar(Avatar);
        await Application.Current.MainPage.Navigation.PopAsync();
    }

    [RelayCommand]
    void SetSkinLight() => ChangeSkin("#FFDCB9");
    [RelayCommand]
    void SetSkinMedium() => ChangeSkin("#C68642");
    [RelayCommand]
    void SetSkinDark() => ChangeSkin("#8D5524");

    [RelayCommand]
    void SetHairDark() => ChangeHair("#3C2260");
    [RelayCommand]
    void SetHairBlond() => ChangeHair("#D4A843");
    [RelayCommand]
    void SetHairRed() => ChangeHair("#B83A20");

    [RelayCommand]
    void SetEyeBlue() => ChangeEye("#5A8CD2");
    [RelayCommand]
    void SetEyeGreen() => ChangeEye("#3A9A5C");
    [RelayCommand]
    void SetEyeBrown() => ChangeEye("#7A4A2A");

    [RelayCommand]
    void SetClothingBlue() => ChangeClothing("#506ECC");
    [RelayCommand]
    void SetClothingRed() => ChangeClothing("#CC5050");
    [RelayCommand]
    void SetClothingGreen() => ChangeClothing("#4A9A5A");

    void ChangeSkin(string colorCode)
    {
        Avatar.SkinColor = colorCode;
        UpdateAvatar();
    }

    void ChangeHair(string colorCode)
    {
        Avatar.HairColor = colorCode;
        UpdateAvatar();
    }

    void ChangeEye(string colorCode)
    {
        Avatar.EyeColor = colorCode;
        UpdateAvatar();
    }

    void ChangeClothing(string colorCode)
    {
        Avatar.ClothingColor = colorCode;
        UpdateAvatar();
    }

    void UpdateAvatar()
    {
        Drawable.Avatar = Avatar;
        
        OnPropertyChanged(nameof(Drawable));

        
        if (OnRefresh != null)
        {
            OnRefresh();
        }
    }
}

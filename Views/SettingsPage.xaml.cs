using Transactions.Services;
using Transactions.ViewModels;

namespace Transactions.Views;

public partial class SettingsPage : ContentPage
{
    private SettingsPageVM vm;

    public SettingsPage(SettingsPageVM viewModel)
    {
        InitializeComponent();
        vm = viewModel;
        BindingContext = vm;

        LocalizationService.Instance.UpdateFlowDirection(this);
        LocalizationService.Instance.LanguageChanged += () =>
        {
            LocalizationService.Instance.UpdateFlowDirection(this);
        };
    }
  
    private void FarsiBTN_Clicked(object sender, EventArgs e)
    {
        LocalizationService.Instance.SetLanguage("fa");
    }

    private void ArabicBTN_Clicked(object sender, EventArgs e)
    {        
        LocalizationService.Instance.SetLanguage("ar");
    }

    private void EnglishBTN_Clicked(object sender, EventArgs e)
    {       
        LocalizationService.Instance.SetLanguage("en");
    }

    private async void BaleButton_Clicked(object sender, EventArgs e)
    {
        await Launcher.OpenAsync(new Uri("https://web.bale.ai/@heymn"));
    }

    private async void TelegramButton_Clicked(object sender, EventArgs e)
    {
        await Launcher.OpenAsync(new Uri("https://t.me/heymn_hmn"));
    }

    private async void InstagramButton_Clicked(object sender, EventArgs e)
    {
        await Launcher.OpenAsync(new Uri("https://instagram.com/_heycamp_")); // شماره با فرمت بین‌المللی
    }
    //private async void InstagramButton_Clicked(object sender, EventArgs e)
    //{
    //    await Launcher.OpenAsync(new Uri("https://wa.me/989023349043")); // شماره با فرمت بین‌المللی
    //}
}
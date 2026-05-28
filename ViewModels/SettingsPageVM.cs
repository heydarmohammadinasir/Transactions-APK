using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Transactions.Services;

namespace Transactions.ViewModels;

public partial class SettingsPageVM : ObservableObject
{
    private readonly TransactionService _transactionService;
   
    public SettingsPageVM(TransactionService transactionService)
    {
        _transactionService = transactionService ?? throw new ArgumentNullException(nameof(transactionService));             
    }

    [RelayCommand]
    private async Task CreateBackupAsync()
    {
        try
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "Transactions.db");
            string fileName = $"TransactionsBackup_{DateTime.Now:yyyyMMdd_HHmmss}.db";
           
            using var sourceStream = File.OpenRead(dbPath);
           
            var fileResult = await FileSaver.Default.SaveAsync(fileName, sourceStream);

            if (fileResult != null)
            {
                await Application.Current.MainPage.DisplayAlert(
                    LocalizationService.Instance["BackupSaved"],
                    LocalizationService.Instance["BackupSavedSuccess"],
                    LocalizationService.Instance["OK"]);
            }
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert(
                LocalizationService.Instance["Error"],
                ex.Message,
                LocalizationService.Instance["OK"]);
        }
    }

    [RelayCommand]
    private async Task RestoreBackupAsync()
    {
        try
        {            
            var fileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.iOS, new[] { "public.database" } },
            { DevicePlatform.Android, new[] { "application/octet-stream" } },
            { DevicePlatform.WinUI, new[] { ".db" } },
            { DevicePlatform.MacCatalyst, new[] { "public.database" } }
        });

            var pickOptions = new PickOptions
            {
                PickerTitle = LocalizationService.Instance["SelectBackupFile"],
                FileTypes = fileTypes
            };

            
            var fileResult = await FilePicker.Default.PickAsync(pickOptions);
            if (fileResult == null)
                return;

            // مسیر دیتابیس اپلیکیشن
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "Transactions.db");
            
            using var sourceStream = await fileResult.OpenReadAsync();
            using var destStream = File.Open(dbPath, FileMode.Create, FileAccess.Write);
            await sourceStream.CopyToAsync(destStream);

            await Application.Current.MainPage.DisplayAlert(
                LocalizationService.Instance["RestoreSuccessTitle"],
                LocalizationService.Instance["RestoreSuccessMessage"],
                LocalizationService.Instance["OK"]);
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert(
                LocalizationService.Instance["Error"],
                ex.Message,
                LocalizationService.Instance["OK"]);
        }
    }
  
    [RelayCommand]
    private async Task ClearAllAsync()
    {
        // نمایش Alert برای تایید
        bool confirmed = await Application.Current.MainPage.DisplayAlert(
            LocalizationService.Instance["ClearDataWarningTitle"],
            LocalizationService.Instance["ClearDataWarningContent"],
            LocalizationService.Instance["DeletingDataYes"],
            LocalizationService.Instance["DeletingDataNo"]             
        );

        if (!confirmed)
            return;
        
        // پاک کردن تمام یادداشت‌ها
        await _transactionService.ClearAllData();
      
        // نمایش پیام موفقیت
        await Application.Current.MainPage.DisplayAlert(
            LocalizationService.Instance["DeletingDataSuccess"],
            LocalizationService.Instance["AllTransactionsDeleted"],
            LocalizationService.Instance["OK"]
        );
    }
}
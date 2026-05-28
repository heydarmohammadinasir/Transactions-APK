using AsyncAwaitBestPractices;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mopups.Services;
using System.Collections.ObjectModel;
using Transactions.Models;
using Transactions.Services;
using Transactions.Views.Popups;

namespace Transactions.ViewModels;

public partial class TransactionsVM : ObservableObject
{
    private readonly TransactionService _transactionService;
    
    // لیست واقعی تراکنش‌ها
    [ObservableProperty]
    private ObservableCollection<Transaction> transactions = new();

    [ObservableProperty] private bool isDetailsVisible;
    [ObservableProperty] private string detailsText;

    #region Footer
    [ObservableProperty] private decimal incomeAmount;
    [ObservableProperty] private decimal expenseAmount;
    [ObservableProperty] private decimal balanceAmount;

    public async Task LoadAmountsAsync()
    {
        IncomeAmount = await _transactionService.GetTotalIncome();
        ExpenseAmount = await _transactionService.GetTotalExpense();
        BalanceAmount = await _transactionService.GetBalance();
    }
    #endregion

    public TransactionsVM(TransactionService transactionService, SettingsPageVM vm)
    {
        _transactionService = transactionService ?? throw new ArgumentNullException(nameof(transactionService));

        // بارگذاری اولیه (فقط فراخوانی، نتیجه در UI thread اعمال می‌شود)
        LoadTransactions().SafeFireAndForget();
        _ = LoadAmountsAsync();       
    }

    // 📌 بارگذاری تراکنش‌ها
    private async Task LoadTransactions()
    {
        var list = await _transactionService.GetAll();

        // حتماً تغییرات Collection را در ترد UI انجام بدهیم
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Transactions.Clear();
            foreach (var t in list)
                Transactions.Add(t);
        });
    }

    [RelayCommand]
    private async Task SettingsPage()
    {
        await Shell.Current.GoToAsync("SettingsPage");
    }

    // سرچ و debounce
    [ObservableProperty] private string searchText;
    private System.Timers.Timer _debounceTimerTransactions;

    private async Task SearchTransactions()
    {
        List<Transaction> filtered;

        if (string.IsNullOrWhiteSpace(SearchText))
            filtered = await _transactionService.GetAll();
        else
            filtered = _transactionService.SearchTransactions(SearchText);

        MainThread.BeginInvokeOnMainThread(() =>
        {
            Transactions.Clear();
            foreach (var t in filtered)
                Transactions.Add(t);
        });
    }

    partial void OnSearchTextChanged(string value)
    {
        _debounceTimerTransactions?.Stop();
        _debounceTimerTransactions?.Dispose();

        _debounceTimerTransactions = new System.Timers.Timer(400) { AutoReset = false };
        _debounceTimerTransactions.Elapsed += (s, e) =>
        {
            // چون Timer در threadpool اجرا میشه، فراخوانی SearchTransactions را در UI thread یا ساده صدا بزن
            SearchTransactions();
        };
        _debounceTimerTransactions.Start();
    }

    [ObservableProperty] private string fromDateShamsi;
    [ObservableProperty] private string toDateShamsi;

    [RelayCommand]   
    private async Task SearchByRange()
    {
        // اگر هیچ فیلدی پر نشده => همه تراکنش‌ها رو لود کن
        if (string.IsNullOrWhiteSpace(FromDateShamsi) && string.IsNullOrWhiteSpace(ToDateShamsi))
        {
            // اگر خالی بود، همه تراکنش‌ها رو لود کن
            var all = await _transactionService.GetAll();
            UpdateAmounts(all); // محاسبه اعداد برای همه
            LoadTransactions(all);            
            return;
        }

        // اگر یکی خالی است می‌تونی تصمیم بگیری (درخواست قبلیت: return)
        if (string.IsNullOrWhiteSpace(FromDateShamsi) || string.IsNullOrWhiteSpace(ToDateShamsi))
            await Toast.Make(LocalizationService.Instance["EnterDates"], ToastDuration.Short).Show();
           
        var results = _transactionService.SearchTransactionsByDateRange(FromDateShamsi, ToDateShamsi);

        // لود لیست و آپدیت اعداد
        LoadTransactions(results);
        UpdateAmounts(results);
    }

    // متد کمکی برای محاسبه اعداد
    private void UpdateAmounts(List<Transaction> transactions)
    {
        decimal income = 0;
        decimal expense = 0;

        foreach (var t in transactions)
        {
            if (t.IsIncome)
                income += t.Amount;
            else
                expense += t.Amount;
        }

        decimal balance = income - expense;

        // آپدیت کردن پراپرتی‌ها تا XAML تغییر کنه
        IncomeAmount = income;
        ExpenseAmount = expense;
        BalanceAmount = balance;
    }

    // متد کمکی برای پر کردن لیست
    private void LoadTransactions(List<Transaction> transactions)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Transactions.Clear();
            foreach (var t in transactions)
                Transactions.Add(t);
        });
    }

    // اگر می‌خواهی وقتی فیلدها خالی شدند بصورت زنده همه لیست ری‌لود شود:
    partial void OnFromDateShamsiChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(FromDateShamsi) && string.IsNullOrWhiteSpace(ToDateShamsi))
        {
            _ = SearchByRange();
        }
    }

    partial void OnToDateShamsiChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(FromDateShamsi) && string.IsNullOrWhiteSpace(ToDateShamsi))
        {
            _ = SearchByRange();
        }
    }

    [ObservableProperty]
    public ObservableCollection<Transaction> items = new ObservableCollection<Transaction>();

    // حذف با تأیید کاربر و اجرای حذف در بک‌گراند
    [RelayCommand]
    private async Task DeleteTransactionAsync(Transaction transaction)
    {
        if (transaction == null) return;

        bool confirmed = await Application.Current.MainPage.DisplayAlert(
        LocalizationService.Instance["DeleteWarningAlert"],
        LocalizationService.Instance["DeleteAlertContent"],
        LocalizationService.Instance["DeleteNoteOK"],
        LocalizationService.Instance["DeleteNoteCancel"]);

        if (!confirmed) return;

        try
        {
            await _transactionService.Delete(transaction.Id);
            await LoadTransactions();
            await LoadAmountsAsync();
        }
        catch (Exception ex)
        {

        }
    }

    // 📌 نمایش پاپ‌آپ افزودن تراکنش
    [RelayCommand]
    private async Task ShowAddTransactionPopup()
    {
        var popup = new AddTransactionPopup(_transactionService, this, async () =>
        {
            await LoadTransactions(); // بعد از ثبت، لیست آپدیت میشه
            await LoadAmountsAsync(); // و مقادیر فوتر هم آپدیت شود
        });

        await MopupService.Instance.PushAsync(popup);
    }

    //// 📌 حذف تراکنش
    //[RelayCommand]
    //private async Task DeleteTransaction(Transaction transaction)
    //{
    //    if (transaction == null) return;

    //    await _transactionService.Delete(transaction.Id);
    //    await LoadTransactions();
    //    await LoadAmountsAsync();
    //}

    [RelayCommand]
    private async Task ShowDetails(int id)
    {
        var tran = Transactions.FirstOrDefault(x => x.Id == id);
        if (tran == null) return;

        DetailsText = tran.Description;
        IsDetailsVisible = true;
    }

    [RelayCommand] private void CloseDetails() => IsDetailsVisible = false;
}
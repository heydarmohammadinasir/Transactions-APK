using Mopups.Pages;
using Mopups.Services;
using System.Globalization;
using Transactions.Services;
using Transactions.ViewModels;

namespace Transactions.Views.Popups;

public partial class AddTransactionPopup : PopupPage
{
    public AddTransactionPopup(TransactionService service, TransactionsVM transactionsVM, Func<Task> onAdded)
    {
        InitializeComponent();

        BindingContext = new AddTransactionPopupVM(service, transactionsVM, async () =>
        {
            await onAdded();
            await MopupService.Instance.PopAsync(); // بستن پاپ‌آپ بعد از ذخیره
        });

        LocalizationService.Instance.UpdateFlowDirection(this);
        LocalizationService.Instance.LanguageChanged += () =>
        {
            LocalizationService.Instance.UpdateFlowDirection(this);
        };
    }

    // اینجا متد Event Handler را اضافه می‌کنیم
    private void AmountEntry_Unfocused(object sender, FocusEventArgs e)
    {
        var vm = BindingContext as AddTransactionPopupVM;
        if (vm == null) return;

        if (double.TryParse(vm.AmountText?.Replace("ریال", "").Trim(),
                            NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
                            CultureInfo.InvariantCulture,
                            out double val))
        {
            vm.AmountText = val.ToString("N0", CultureInfo.InvariantCulture) + " ریال";
            vm.Amount = (decimal)val; // مقدار واقعی برای ذخیره در دیتابیس
        }
        else
        {
            vm.AmountText = "";
            vm.Amount = 0;
        }
    }
}
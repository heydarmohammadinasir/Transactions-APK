using Transactions.Services;
using Transactions.ViewModels;

namespace Transactions.Views;

public partial class TransactionsPage : ContentPage
{
	public TransactionsPage(TransactionsVM vm)
	{
		InitializeComponent();
        BindingContext = vm;

        LocalizationService.Instance.UpdateFlowDirection(this);
        LocalizationService.Instance.LanguageChanged += () =>
        {
            LocalizationService.Instance.UpdateFlowDirection(this);
        };
    }
}
using GroceryItems.ViewModels;

namespace GroceryItems;

public partial class HistoryPage : ContentPage
{
	private readonly HistoryViewModel _vm;
	public HistoryPage()
	{
		InitializeComponent();
		_vm = new HistoryViewModel();
		BindingContext = _vm;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadHistoryAsync();

        // Refresh the CollectionView
        HistoryCollectionView.ItemsSource = null;
        HistoryCollectionView.ItemsSource = _vm.Checkouts;

        // Show empty state if no history
        EmptyLabel.IsVisible = _vm.Checkouts.Count == 0;
    }

    private async void OnBackClicked(object sender, EventArgs e)
        => await Navigation.PopAsync();
}
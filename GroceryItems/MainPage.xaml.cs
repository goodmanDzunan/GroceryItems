using GroceryItems.Models;
using GroceryItems.Services;
using GroceryItems.ViewModels;

namespace GroceryItems;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _vm;
    private readonly DatabaseService _db = new();

    public MainPage()
    {
        InitializeComponent();
        _vm = new MainViewModel();
        BindingContext = _vm;
    }

    private async void OnAddItemClicked(object sender, EventArgs e)
    {
        var name = ItemNameEntry.Text?.Trim();
        var priceText = ItemPriceEntry.Text?.Trim()
                                           .Replace("R", "")
                                           .Replace(",", ".");

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Oops", "Please enter an item name.", "OK");
            return;
        }

        if (!decimal.TryParse(priceText,
                              System.Globalization.NumberStyles.Any,
                              System.Globalization.CultureInfo.InvariantCulture,
                              out decimal price) || price < 0)
        {
            await DisplayAlert("Oops", "Please enter a valid price (e.g. R29.99).", "OK");
            return;
        }

        _vm.AddItem(name, price);

        ItemNameEntry.Text = string.Empty;
        ItemPriceEntry.Text = string.Empty;

        // Refresh the CollectionView
        GroceryCollectionView.ItemsSource = null;
        GroceryCollectionView.ItemsSource = _vm.Items;
    }

    private async void OnClearAllClicked(object sender, EventArgs e)
    {
        if (_vm.Items.Count == 0) return;

        bool confirmed = await DisplayAlert(
            "Clear List",
            "Remove all items from your list?",
            "Yes, clear", "Cancel");

        if (!confirmed) return;

        _vm.Items.Clear();
        GroceryCollectionView.ItemsSource = null;
        GroceryCollectionView.ItemsSource = _vm.Items;
    }

    //Checkout: save to DB then clear the list 
    private async void OnCheckoutClicked(object sender, EventArgs e)
    {
        if (_vm.Items.Count == 0)
        {
            await DisplayAlert("Empty List", "Add some items first!", "OK");
            return;
        }

        //Build the record
        var record = new CheckoutRecord
        {
            DateDisplay = DateTime.Now.ToString("dd MMM yyyy, HH:mm"),
            Total = _vm.TotalPrice,
            TotalDisplay = _vm.TotalPriceDisplay
        };

        //Build the line items
        var items = _vm.Items.Select(i => new CheckoutItem
        {
            Name = i.Name,
            Quantity = i.Quantity,
            UnitPrice = i.Price,
            LineTotal = i.LineTotal,
            LineTotalDisplay = $"R{i.LineTotal:0.00}"
        }).ToList();

        //save to SQLite
        await _db.SaveCheckoutAsync(record, items);

        await DisplayAlert(
            "Checkout Complete🛒",
            $"{_vm.TotalQuantity} item(s) worth {_vm.TotalPriceDisplay} saved to history.",
            "OK");

        //Clear the list for a fresh shopping
        _vm.Items.Clear();
        GroceryCollectionView.ItemsSource = null;
        GroceryCollectionView.ItemsSource= _vm.Items;
    }

    //Navigate to history page
    private async void OnHistoryClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new HistoryPage());
}
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using GroceryItems.Models;

namespace GroceryItems.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    public ObservableCollection<GroceryItem> Items { get; } = new();

    public int TotalQuantity => Items.Sum(i => i.Quantity);
    public decimal TotalPrice => Items.Sum(i => i.LineTotal);
    public string TotalPriceDisplay => $"R{TotalPrice:0.00}";
    public string TotalItemsDisplay => $"Total Items: {TotalQuantity}";
    public string ItemCountDisplay => $"Groceries ({Items.Count} items)";

    public ICommand IncreaseCommand { get; }
    public ICommand DecreaseCommand { get; }
    public ICommand DeleteItemCommand { get; }

    public MainViewModel()
    {
        // Whenever the collection itself changes (add/remove), refresh totals
        Items.CollectionChanged += (_, _) => RefreshTotals();

        IncreaseCommand = new Command<GroceryItem>(item =>
        {
            if (item is null) return;
            item.Quantity++;
            RefreshTotals();          // ← update totals on every tap
        });

        DecreaseCommand = new Command<GroceryItem>(item =>
        {
            if (item is null || item.Quantity <= 1) return;
            item.Quantity--;
            RefreshTotals();          // ← update totals on every tap
        });

        DeleteItemCommand = new Command<GroceryItem>(item =>
        {
            if (item is null) return;
            Items.Remove(item);
            // CollectionChanged fires automatically → RefreshTotals called
        });
    }

    public void AddItem(string name, decimal price)
    {
        var existing = Items.FirstOrDefault(
            i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (existing is not null)
        {
            existing.Quantity++;
            RefreshTotals();
        }
        else
        {
            Items.Add(new GroceryItem { Name = name, Price = price });
            // CollectionChanged fires automatically → RefreshTotals called
        }
    }

    // Fires property-change notifications so the UI re-reads all totals
    private void RefreshTotals()
    {
        OnPropertyChanged(nameof(TotalPrice));
        OnPropertyChanged(nameof(TotalPriceDisplay));
        OnPropertyChanged(nameof(TotalQuantity));
        OnPropertyChanged(nameof(TotalItemsDisplay));
        OnPropertyChanged(nameof(ItemCountDisplay));
    }

    // ── INotifyPropertyChanged ──────────────────────────────────────────────
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
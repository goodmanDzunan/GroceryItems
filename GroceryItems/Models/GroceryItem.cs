using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GroceryItems.Models;

public class GroceryItem : INotifyPropertyChanged
{
    private string _name = string.Empty;
    private decimal _price;
    private int _quantity = 1;

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public decimal Price
    {
        get => _price;
        set
        {
            _price = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PriceDisplay));
            OnPropertyChanged(nameof(LineTotal));
        }
    }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (value < 1) return;
            _quantity = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(LineTotal));
            OnPropertyChanged(nameof(PriceDisplay)); // re-fires so the label updates live
        }
    }

    public decimal LineTotal => Price * Quantity;

    // Shows live total for this item, e.g. "R17.99" → "R35.98" when qty = 2
    public string PriceDisplay => $"R{LineTotal:0.00}";

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
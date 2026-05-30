using GroceryItems.Services;
using GroceryItems.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GroceryItems.ViewModels
{
    // Wraps a CheckoutRecord with expand/collapse state and its loaded items
    public class CheckoutEntry : INotifyPropertyChanged
    {
        private bool _isExpanded;

        public CheckoutRecord Record { get; set; } = new();
        public ObservableCollection<CheckoutItem> Items { get; set; } = new();

        public bool IsExpanded
        {
            get => _isExpanded;
            set { _isExpanded = value; OnPropertyChanged(); OnPropertyChanged(nameof(ExpandIcon)); }
        }

        public string ExpandIcon => IsExpanded ? "▲" : "▼";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    public class HistoryViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _db = new();

        public ObservableCollection<CheckoutEntry> Checkouts { get; } = new();

        public ICommand ToggleExpandCommand { get; }
        public ICommand DeleteCommand { get; }

        public HistoryViewModel()
        {
            ToggleExpandCommand = new Command<CheckoutEntry>(entry =>
            {
                if (entry is null) return;
                entry.IsExpanded = !entry.IsExpanded;
            });

            DeleteCommand = new Command<CheckoutEntry>(async entry =>
            {
                if (entry is null) return;
                await _db.DeleteCheckoutAsync(entry.Record);
                Checkouts.Remove(entry);
                OnPropertyChanged(nameof(Checkouts));
            });
        }

        public async Task LoadHistoryAsync()
        {
            Checkouts.Clear();

            var records = await _db.GetCheckoutsAsync();
            foreach (var record in records)
            {
                var items = await _db.GetItemsForCheckoutAsync(record.Id);
                Checkouts.Add(new CheckoutEntry
                {
                    Record = record,
                    Items = new ObservableCollection<CheckoutItem>(items)
                });
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}


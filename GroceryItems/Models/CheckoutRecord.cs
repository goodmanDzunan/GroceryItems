using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryItems.Models
{
    // Represents one checkout session
    public class CheckoutRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string DateDisplay { get; set; } = string.Empty; // e.g. "10 Apr 2026, 14:32"
        public string TotalDisplay { get; set; } = string.Empty; // e.g. "R89.50"
        public decimal Total { get; set; }
    }

    // Represents one line item inside a checkout
    public class CheckoutItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int CheckoutRecordId { get; set; } // foreign key
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public string LineTotalDisplay { get; set; } = string.Empty;
    }
}

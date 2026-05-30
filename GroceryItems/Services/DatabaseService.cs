using GroceryItems.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryItems.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _db;

        // Path to the SQLite file on the device
        private static string DbPath => Path.Combine(
            FileSystem.AppDataDirectory, "grocery_history.db3");

        // Lazily initialise the connection and create tables once
        private async Task InitAsync()
        {
            if (_db is not null) return;

            _db = new SQLiteAsyncConnection(DbPath,
                SQLiteOpenFlags.ReadWrite |
                SQLiteOpenFlags.Create |
                SQLiteOpenFlags.SharedCache);

            await _db.CreateTableAsync<CheckoutRecord>();
            await _db.CreateTableAsync<CheckoutItem>();
        }


        //Save a new checkout
        public async Task SaveCheckoutAsync(CheckoutRecord record, List<CheckoutItem> items)
        {
            await InitAsync();

            // Insert the parent record and get its new Id
            await _db!.InsertAsync(record);

            // Attach the foreign key and insert each item
            foreach (var item in items)
            {
                item.CheckoutRecordId = record.Id;
                await _db.InsertAsync(item);
            }
        }

        //Load all checkouts (newest first)
        public async Task<List<CheckoutRecord>> GetCheckoutsAsync()
        {
            await InitAsync();
            return await _db!.Table<CheckoutRecord>()
                             .OrderByDescending(r => r.Id)
                             .ToListAsync();
        }

        //Load items for a specific checkout 
        public async Task<List<CheckoutItem>> GetItemsForCheckoutAsync(int checkoutRecordId)
        {
            await InitAsync();
            return await _db!.Table<CheckoutItem>()
                             .Where(i => i.CheckoutRecordId == checkoutRecordId)
                             .ToListAsync();
        }

        //Delete a single checkout and its items
        public async Task DeleteCheckoutAsync(CheckoutRecord record)
        {
            await InitAsync();
            await _db!.Table<CheckoutItem>()
                      .DeleteAsync(i => i.CheckoutRecordId == record.Id);
            await _db!.DeleteAsync(record);
        }
    }
}

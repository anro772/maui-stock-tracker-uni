using SQLite;
using maui.Models;

namespace maui.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public DatabaseService()
        {
        }

        private async Task InitAsync()
        {
            if (_database != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "stocktracker.db3");
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<WatchlistStock>();
            await _database.CreateTableAsync<StockHistory>();
            await _database.CreateTableAsync<UserSetting>();
        }

        // Watchlist operations
        public async Task<List<WatchlistStock>> GetWatchlistAsync()
        {
            await InitAsync();
            return await _database.Table<WatchlistStock>().ToListAsync();
        }

        public async Task<WatchlistStock> GetWatchlistStockAsync(string symbol)
        {
            await InitAsync();
            return await _database.Table<WatchlistStock>()
                .Where(w => w.Symbol == symbol)
                .FirstOrDefaultAsync();
        }

        public async Task<int> AddToWatchlistAsync(WatchlistStock stock)
        {
            await InitAsync();
            stock.AddedDate = DateTime.Now;
            stock.LastUpdated = DateTime.Now;
            return await _database.InsertAsync(stock);
        }

        public async Task<int> UpdateWatchlistStockAsync(WatchlistStock stock)
        {
            await InitAsync();
            stock.LastUpdated = DateTime.Now;
            return await _database.UpdateAsync(stock);
        }

        public async Task<int> DeleteWatchlistStockAsync(WatchlistStock stock)
        {
            await InitAsync();
            return await _database.DeleteAsync(stock);
        }

        public async Task<bool> IsInWatchlistAsync(string symbol)
        {
            await InitAsync();
            var stock = await _database.Table<WatchlistStock>()
                .Where(w => w.Symbol == symbol)
                .FirstOrDefaultAsync();
            return stock != null;
        }

        // Stock history operations
        public async Task<List<StockHistory>> GetStockHistoryAsync(string symbol)
        {
            await InitAsync();
            return await _database.Table<StockHistory>()
                .Where(h => h.Symbol == symbol)
                .OrderBy(h => h.Date)
                .ToListAsync();
        }

        public async Task<int> SaveStockHistoryAsync(List<StockHistory> history)
        {
            await InitAsync();
            return await _database.InsertAllAsync(history);
        }

        public async Task<int> ClearOldHistoryAsync(string symbol)
        {
            await InitAsync();
            return await _database.Table<StockHistory>()
                .DeleteAsync(h => h.Symbol == symbol);
        }

        // User settings operations
        public async Task<string> GetSettingAsync(string key)
        {
            await InitAsync();
            var setting = await _database.Table<UserSetting>()
                .Where(s => s.SettingKey == key)
                .FirstOrDefaultAsync();
            return setting?.SettingValue;
        }

        public async Task<int> SaveSettingAsync(string key, string value)
        {
            await InitAsync();
            var existing = await _database.Table<UserSetting>()
                .Where(s => s.SettingKey == key)
                .FirstOrDefaultAsync();

            if (existing != null)
            {
                existing.SettingValue = value;
                return await _database.UpdateAsync(existing);
            }
            else
            {
                var newSetting = new UserSetting
                {
                    SettingKey = key,
                    SettingValue = value
                };
                return await _database.InsertAsync(newSetting);
            }
        }
    }
}

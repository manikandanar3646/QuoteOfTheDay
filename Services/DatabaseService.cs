using SQLite;
using QuoteOfTheDay.Helpers;
using QuoteOfTheDay.Models;

namespace QuoteOfTheDay.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    private async Task InitAsync()
    {
        if (_database is not null) return;

        _database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        await _database.CreateTableAsync<Quote>();
    }

    public async Task<List<Quote>> GetFavoriteQuotesAsync()
    {
        await InitAsync();
        return await _database!.Table<Quote>().ToListAsync();
    }

    public async Task<bool> IsFavoriteAsync(int quoteId)
    {
        await InitAsync();
        var item = await _database!.Table<Quote>().FirstOrDefaultAsync(q => q.Id == quoteId);
        return item != null;
    }

    public async Task AddFavoriteAsync(Quote quote)
    {
        await InitAsync();
        quote.IsFavorite = true;
        await _database!.InsertOrReplaceAsync(quote);
    }

    public async Task RemoveFavoriteAsync(int quoteId)
    {
        await InitAsync();
        await _database!.DeleteAsync<Quote>(quoteId);
    }
}
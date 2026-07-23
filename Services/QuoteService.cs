using QuoteOfTheDay.Data;
using QuoteOfTheDay.Models;

namespace QuoteOfTheDay.Services;

public class QuoteService
{
    private readonly DatabaseService _databaseService;
    private readonly PreferencesService _preferencesService;
    private readonly List<Quote> _quotes;

    public QuoteService(DatabaseService databaseService, PreferencesService preferencesService)
    {
        _databaseService = databaseService;
        _preferencesService = preferencesService;
        _quotes = SeedQuotes.GetQuotes();
    }

    public List<string> GetCategories() =>
        new() { "All", "Motivation", "Success", "Life", "Happiness", "Wisdom", "Love" };

    public async Task<Quote> GetDailyQuoteAsync()
    {
        var today = DateTime.Now.ToString("yyyy-MM-dd");
        var savedDate = _preferencesService.GetDailyQuoteDate();
        var savedId = _preferencesService.GetDailyQuoteId();

        Quote? dailyQuote = null;

        if (savedDate == today && savedId != -1)
        {
            dailyQuote = _quotes.FirstOrDefault(q => q.Id == savedId);
        }

        if (dailyQuote == null)
        {
            // Fixed: Now calling GetRandomQuoteAsync correctly
            dailyQuote = await GetRandomQuoteAsync();
            _preferencesService.SaveDailyQuote(dailyQuote.Id, today);
        }

        dailyQuote.IsFavorite = await _databaseService.IsFavoriteAsync(dailyQuote.Id);
        return dailyQuote;
    }

    public async Task<Quote> GetRandomQuoteAsync(int currentQuoteId = -1, string category = "All")
    {
        var filteredQuotes = category == "All"
            ? _quotes
            : _quotes.Where(q => q.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!filteredQuotes.Any()) filteredQuotes = _quotes;

        var availableQuotes = filteredQuotes.Where(q => q.Id != currentQuoteId).ToList();
        var listToPick = availableQuotes.Any() ? availableQuotes : filteredQuotes;

        var random = new Random();
        var selected = listToPick[random.Next(listToPick.Count)];

        selected.IsFavorite = await _databaseService.IsFavoriteAsync(selected.Id);
        return selected;
    }

    public async Task<bool> ToggleFavoriteAsync(Quote quote)
    {
        var isFav = await _databaseService.IsFavoriteAsync(quote.Id);
        if (isFav)
        {
            await _databaseService.RemoveFavoriteAsync(quote.Id);
            quote.IsFavorite = false;
            return false;
        }
        else
        {
            await _databaseService.AddFavoriteAsync(quote);
            quote.IsFavorite = true;
            return true;
        }
    }
}
using QuoteOfTheDay.Helpers;

namespace QuoteOfTheDay.Services;

public class PreferencesService
{
    public int GetDailyQuoteId() => Preferences.Default.Get(Constants.KeyDailyQuoteId, -1);
    public string GetDailyQuoteDate() => Preferences.Default.Get(Constants.KeyDailyQuoteDate, string.Empty);

    public void SaveDailyQuote(int quoteId, string date)
    {
        Preferences.Default.Set(Constants.KeyDailyQuoteId, quoteId);
        Preferences.Default.Set(Constants.KeyDailyQuoteDate, date);
    }
}
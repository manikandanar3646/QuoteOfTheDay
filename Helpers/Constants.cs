namespace QuoteOfTheDay.Helpers;

public static class Constants
{
    public const string DatabaseFilename = "QuoteOfTheDay.db3";

    public const SQLite.SQLiteOpenFlags Flags =
        SQLite.SQLiteOpenFlags.ReadWrite |
        SQLite.SQLiteOpenFlags.Create |
        SQLite.SQLiteOpenFlags.SharedCache;

    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);

    public const string KeyDailyQuoteId = "daily_quote_id";
    public const string KeyDailyQuoteDate = "daily_quote_date";
}
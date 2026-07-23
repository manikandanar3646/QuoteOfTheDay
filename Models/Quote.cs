using SQLite;
using CommunityToolkit.Mvvm.ComponentModel;

namespace QuoteOfTheDay.Models;

public partial class Quote : ObservableObject
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Text { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    [ObservableProperty]
    private bool _isFavorite;
}
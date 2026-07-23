using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuoteOfTheDay.Models;
using QuoteOfTheDay.Services;

namespace QuoteOfTheDay.ViewModels;

public partial class FavoritesViewModel : BaseViewModel
{
    private readonly DatabaseService _databaseService;
    private readonly QuoteService _quoteService;

    public ObservableCollection<Quote> Favorites { get; } = new();

    [ObservableProperty]
    private bool _isEmpty;

    public FavoritesViewModel(DatabaseService databaseService, QuoteService quoteService)
    {
        _databaseService = databaseService;
        _quoteService = quoteService;
        Title = "Favorites";
    }

    public async Task LoadFavoritesAsync()
    {
        IsBusy = true;
        try
        {
            Favorites.Clear();
            var favs = await _databaseService.GetFavoriteQuotesAsync();
            foreach (var item in favs)
            {
                item.IsFavorite = true;
                Favorites.Add(item);
            }
            IsEmpty = !Favorites.Any();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RemoveFavoriteAsync(Quote quote)
    {
        if (quote == null) return;

        await _quoteService.ToggleFavoriteAsync(quote);
        Favorites.Remove(quote);
        IsEmpty = !Favorites.Any();
    }

    [RelayCommand]
    private async Task ShareQuoteAsync(Quote quote)
    {
        if (quote == null) return;

        try
        {
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Text = $"\"{quote.Text}\"\n\n— {quote.Author}",
                Title = "Share Quote"
            });
        }
        catch (Exception)
        {
            // Handle canceled shares gracefully
        }
    }
}
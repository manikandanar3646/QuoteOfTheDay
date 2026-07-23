using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuoteOfTheDay.Models;
using QuoteOfTheDay.Services;

namespace QuoteOfTheDay.ViewModels;

public partial class HomeViewModel : BaseViewModel
{
    private readonly QuoteService _quoteService;

    [ObservableProperty]
    private Quote? _currentQuote;

    [ObservableProperty]
    private string _selectedCategory = "All";

    public ObservableCollection<string> Categories { get; } = new();

    public HomeViewModel(QuoteService quoteService)
    {
        _quoteService = quoteService;
        Title = "Quote of the Day";

        foreach (var cat in _quoteService.GetCategories())
        {
            Categories.Add(cat);
        }
    }

    public async Task InitializeAsync()
    {
        if (CurrentQuote == null)
        {
            CurrentQuote = await _quoteService.GetDailyQuoteAsync();
        }
        else
        {
            CurrentQuote.IsFavorite = await _quoteService.ToggleFavoriteAsync(CurrentQuote);
            // Toggle twice to restore state while refreshing IsFavorite flag safely
            await _quoteService.ToggleFavoriteAsync(CurrentQuote);
        }
    }

    [RelayCommand]
    private async Task RefreshQuoteAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            CurrentQuote = await _quoteService.GetRandomQuoteAsync(CurrentQuote?.Id ?? -1, SelectedCategory);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ToggleFavoriteAsync()
    {
        if (CurrentQuote == null) return;

        bool added = await _quoteService.ToggleFavoriteAsync(CurrentQuote);
        string msg = added ? "Added to favorites" : "Removed from favorites";

        if (Shell.Current != null)
            await Shell.Current.DisplayAlert("Favorites", msg, "OK");
    }

    [RelayCommand]
    private async Task ShareQuoteAsync()
    {
        if (CurrentQuote == null) return;

        try
        {
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Text = $"\"{CurrentQuote.Text}\"\n\n— {CurrentQuote.Author}",
                Title = "Share Quote"
            });
        }
        catch (Exception)
        {
            // Silently handle canceled shares
        }
    }

    [RelayCommand]
    private async Task SelectCategoryAsync(string category)
    {
        if (SelectedCategory == category) return;
        SelectedCategory = category;
        await RefreshQuoteAsync();
    }
}
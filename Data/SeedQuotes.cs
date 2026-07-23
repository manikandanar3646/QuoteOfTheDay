using QuoteOfTheDay.Models;

namespace QuoteOfTheDay.Data;

public static class SeedQuotes
{
    public static List<Quote> GetQuotes() => new()
    {
        new Quote { Id = 1, Text = "The only way to do great work is to love what you do.", Author = "Steve Jobs", Category = "Success" },
        new Quote { Id = 2, Text = "Life is what happens when you're busy making other plans.", Author = "John Lennon", Category = "Life" },
        new Quote { Id = 3, Text = "Get your facts first, then you can distort them as you please.", Author = "Mark Twain", Category = "Wisdom" },
        new Quote { Id = 4, Text = "Spread love everywhere you go. Let no one ever come to you without leaving happier.", Author = "Mother Teresa", Category = "Love" },
        new Quote { Id = 5, Text = "The future belongs to those who believe in the beauty of their dreams.", Author = "Eleanor Roosevelt", Category = "Motivation" },
        new Quote { Id = 6, Text = "Happiness depends upon ourselves.", Author = "Aristotle", Category = "Happiness" },
        new Quote { Id = 7, Text = "In the middle of difficulty lies opportunity.", Author = "Albert Einstein", Category = "Success" },
        new Quote { Id = 8, Text = "It is during our darkest moments that we must focus to see the light.", Author = "Aristotle", Category = "Wisdom" },
        new Quote { Id = 9, Text = "Success is not final, failure is not fatal: it is the courage to continue that counts.", Author = "Winston Churchill", Category = "Motivation" },
        new Quote { Id = 10, Text = "The purpose of our lives is to be happy.", Author = "Dalai Lama", Category = "Happiness" },
        new Quote { Id = 11, Text = "You only live once, but if you do it right, once is enough.", Author = "Mae West", Category = "Life" },
        new Quote { Id = 12, Text = "Being deeply loved by someone gives you strength, while loving someone deeply gives you courage.", Author = "Lao Tzu", Category = "Love" },
        new Quote { Id = 13, Text = "Believe you can and you're halfway there.", Author = "Theodore Roosevelt", Category = "Motivation" },
        new Quote { Id = 14, Text = "Action is the foundational key to all success.", Author = "Pablo Picasso", Category = "Success" },
        new Quote { Id = 15, Text = "Turn your wounds into wisdom.", Author = "Oprah Winfrey", Category = "Wisdom" },
        new Quote { Id = 16, Text = "The best thing to hold onto in life is each other.", Author = "Audrey Hepburn", Category = "Love" },
        new Quote { Id = 17, Text = "Happiness is not something readymade. It comes from your own actions.", Author = "Dalai Lama", Category = "Happiness" },
        new Quote { Id = 18, Text = "Do one thing every day that scares you.", Author = "Eleanor Roosevelt", Category = "Motivation" },
        new Quote { Id = 19, Text = "Anything you can imagine is real.", Author = "Pablo Picasso", Category = "Life" },
        new Quote { Id = 20, Text = "Peace begins with a smile.", Author = "Mother Teresa", Category = "Happiness" },
        new Quote { Id = 21, Text = "It always seems impossible until it's done.", Author = "Nelson Mandela", Category = "Motivation" },
        new Quote { Id = 22, Text = "Simplicity is the ultimate sophistication.", Author = "Leonardo da Vinci", Category = "Wisdom" },
        new Quote { Id = 23, Text = "Where there is love there is life.", Author = "Mahatma Gandhi", Category = "Love" },
        new Quote { Id = 24, Text = "Success usually comes to those who are too busy to be looking for it.", Author = "Henry David Thoreau", Category = "Success" },
        new Quote { Id = 25, Text = "Live in the sunshine, swim the sea, drink the wild air.", Author = "Ralph Waldo Emerson", Category = "Life" },
        new Quote { Id = 26, Text = "Count your age by friends, not years. Count your life by smiles, not tears.", Author = "John Lennon", Category = "Happiness" },
        new Quote { Id = 27, Text = "The secret of getting ahead is getting started.", Author = "Mark Twain", Category = "Success" },
        new Quote { Id = 28, Text = "Wisdom begins in wonder.", Author = "Socrates", Category = "Wisdom" },
        new Quote { Id = 29, Text = "Love all, trust a few, do wrong to none.", Author = "William Shakespeare", Category = "Love" },
        new Quote { Id = 30, Text = "Dream big and dare to fail.", Author = "Norman Vaughan", Category = "Motivation" }
    };
}
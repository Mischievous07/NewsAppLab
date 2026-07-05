using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    private string categoryName;
    public List<Article> ArticlesList;

    public NewsListPage(string category)
    {
        InitializeComponent();

        categoryName = category;
        Title = categoryName;

        ArticlesList = new List<Article>();

        CvArticles.SelectionChanged += CvArticles_SelectionChanged;

        LoadNews();
    }

    private async void LoadNews()
    {
        var apiService = new ApiService();
        var result = await apiService.GetNews(categoryName);

        ArticlesList = result.Articles;
        CvArticles.ItemsSource = ArticlesList;
    }

    private async void CvArticles_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Article selectedArticle)
        {
            await Navigation.PushAsync(new NewsDetailPage(selectedArticle));
        }
    }
}
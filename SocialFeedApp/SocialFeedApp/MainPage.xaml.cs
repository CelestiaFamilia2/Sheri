using System.Collections.ObjectModel;
using SocialFeedApp.Models;
using SocialFeedApp.Services;

namespace SocialFeedApp;

public partial class MainPage : ContentPage
{
    private ObservableCollection<PostModel> _allPosts = new();

    public MainPage()
    {
        InitializeComponent();

        _allPosts = AppState.Posts;
        PostsCollectionView.ItemsSource = _allPosts;
    }

    private async void OnViewPostClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is PostModel selectedPost)
        {
            await Navigation.PushModalAsync(new PostDetailPage(selectedPost));
        }
    }

    private async void OnNewPostClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new NewPostPage());
    }

    private void OnLikeClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is PostModel post)
        {
            if (!post.IsLiked)
            {
                post.LikeCount++;
                post.IsLiked = true;
            }
            else
            {
                if (post.LikeCount > 0)
                    post.LikeCount--;

                post.IsLiked = false;
            }

            RefreshFeed();
        }
    }

    private void OnAllFilterClicked(object sender, EventArgs e)
    {
        PostsCollectionView.ItemsSource = _allPosts;
        SetActiveFilter(AllFilterButton);
    }

    private void OnPublicFilterClicked(object sender, EventArgs e)
    {
        PostsCollectionView.ItemsSource = new ObservableCollection<PostModel>(_allPosts.Where(p => p.IsPublic));
        SetActiveFilter(PublicFilterButton);
    }

    private void OnPrivateFilterClicked(object sender, EventArgs e)
    {
        PostsCollectionView.ItemsSource = new ObservableCollection<PostModel>(_allPosts.Where(p => !p.IsPublic));
        SetActiveFilter(PrivateFilterButton);
    }

    private void SetActiveFilter(Button activeButton)
    {
        var buttons = new[] { AllFilterButton, PublicFilterButton, PrivateFilterButton };

        foreach (var button in buttons)
        {
            button.BackgroundColor = Colors.White;
            button.TextColor = Color.FromArgb("#374151");
        }

        activeButton.BackgroundColor = Color.FromArgb("#4F46E5");
        activeButton.TextColor = Colors.White;
    }

    private void RefreshFeed()
    {
        var currentItems = PostsCollectionView.ItemsSource;
        PostsCollectionView.ItemsSource = null;
        PostsCollectionView.ItemsSource = currentItems;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _allPosts = AppState.Posts;
        PostsCollectionView.ItemsSource = _allPosts;
    }
}
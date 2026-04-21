using SocialFeedApp.Models;

namespace SocialFeedApp;

public partial class PostDetailPage : ContentPage
{
    private readonly PostModel _post;
    private bool _isClosing;

    public PostDetailPage(PostModel post)
    {
        InitializeComponent();
        _post = post;

        ProfileImage.Source = post.UserProfileImage;
        UserNameLabel.Text = post.UserName;
        DateLabel.Text = post.CreatedAt.ToString("MMM dd, yyyy hh:mm tt");
        TitleLabel.Text = post.Title;
        ContentLabel.Text = post.Content;
        VisibilityLabel.Text = post.VisibilityText;

        if (!string.IsNullOrWhiteSpace(post.ImageUrl))
        {
            PostImage.Source = post.ImageUrl;
            PostImage.IsVisible = true;
        }

        CommentsCollectionView.ItemsSource = _post.Comments;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        ModalContainer.TranslationY = 900;
        await ModalContainer.TranslateTo(0, 0, 300, Easing.CubicOut);
    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        await CloseModalAsync();
    }

    private async void OnOverlayTapped(object sender, TappedEventArgs e)
    {
        await CloseModalAsync();
    }

    private async Task CloseModalAsync()
    {
        if (_isClosing)
            return;

        _isClosing = true;
        await ModalContainer.TranslateTo(0, 900, 250, Easing.CubicIn);
        await Navigation.PopModalAsync();
    }

    private void OnPostCommentClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CommentEntry.Text))
            return;

        _post.Comments.Add(new CommentModel
        {
            UserName = "Current User",
            Text = CommentEntry.Text,
            CreatedAt = DateTime.Now
        });

        CommentEntry.Text = string.Empty;
        CommentsCollectionView.ItemsSource = null;
        CommentsCollectionView.ItemsSource = _post.Comments;
    }
}
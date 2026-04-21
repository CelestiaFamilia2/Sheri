using SocialFeedApp.Models;
using SocialFeedApp.Services;

namespace SocialFeedApp;

public partial class NewPostPage : ContentPage
{
    private readonly DateTime _createdAt;
    private string? _selectedImagePath;
    private bool _isClosing;

    public NewPostPage()
    {
        InitializeComponent();

        _createdAt = DateTime.Now;
        DateTimeLabel.Text = _createdAt.ToString("MMM dd, yyyy hh:mm tt");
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

    private async void OnPickImageClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select an Image"
            });

            if (result != null)
            {
                _selectedImagePath = result.FullPath;
                PreviewImage.Source = ImageSource.FromFile(_selectedImagePath);
                PreviewImage.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Unable to pick image: {ex.Message}", "OK");
        }
    }

    private async void OnAddPostClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text) || string.IsNullOrWhiteSpace(ContentEntry.Text))
        {
            await DisplayAlert("Missing Input", "Please fill in both text fields.", "OK");
            return;
        }

        AppState.Posts.Insert(0, new PostModel
        {
            UserName = "Current User",
            UserProfileImage = "photo1.png",
            Title = TitleEntry.Text,
            Content = ContentEntry.Text,
            CreatedAt = _createdAt,
            IsPublic = VisibilitySwitch.IsToggled,
            ImageUrl = string.IsNullOrWhiteSpace(_selectedImagePath) ? "photo2.png" : _selectedImagePath,
            LikeCount = 0
        });

        await DisplayAlert("Success", "Post added successfully.", "OK");
        await CloseModalAsync();
    }
}
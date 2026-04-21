using System.Collections.ObjectModel;

namespace SocialFeedApp.Models
{
    public class PostModel
    {
        public string UserName { get; set; } = "";
        public string UserProfileImage { get; set; } = "dotnet_bot.png";

        public string Title { get; set; } = "";
        public string Content { get; set; } = "";

        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsPublic { get; set; } = true;

        public int LikeCount { get; set; } = 0;

        public bool IsLiked { get; set; } = false;

        public ObservableCollection<CommentModel> Comments { get; set; } = new();

        public int CommentCount => Comments?.Count ?? 0;

        public string VisibilityText => IsPublic ? "Public" : "Private";
    }
}
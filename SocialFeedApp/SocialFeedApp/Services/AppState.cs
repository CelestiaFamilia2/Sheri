using System.Collections.ObjectModel;
using SocialFeedApp.Models;

namespace SocialFeedApp.Services
{
    public static class AppState
    {
        public static ObservableCollection<PostModel> Posts { get; set; } = new()
        {
            new PostModel
            {
                UserName = "Josephine",
                UserProfileImage = "photo1.png",
                Title = "My First Post",
                Content = "Hello! This is my first social feed post in .NET MAUI.",
                CreatedAt = DateTime.Now.AddMinutes(-30),
                IsPublic = true,
                ImageUrl = "photo1.png",
                LikeCount = 5,
                Comments = new ObservableCollection<CommentModel>
                {
                    new CommentModel
                    {
                        UserName = "Classmate",
                        Text = "Nice design!",
                        CreatedAt = DateTime.Now.AddMinutes(-20)
                    }
                }
            },
            new PostModel
            {
                UserName = "Alex",
                UserProfileImage = "photo2.png",
                Title = "Campus Update",
                Content = "We finished our mobile UI activity today.",
                CreatedAt = DateTime.Now.AddHours(-1),
                IsPublic = false,
                ImageUrl = "photo2.png",
                LikeCount = 2,
                Comments = new ObservableCollection<CommentModel>()
            }
        };
    }
}
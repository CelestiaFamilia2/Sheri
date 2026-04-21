namespace SocialFeedApp.Models
{
    public class CommentModel
    {
        public string UserName { get; set; } = "";
        public string Text { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
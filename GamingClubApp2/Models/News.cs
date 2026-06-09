namespace GamingClubApp2.Models
{
    public class News
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? ImagePath { get; set; }
        public string? AuthorId { get; set; }
        public User? Author { get; set; }
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    }
}

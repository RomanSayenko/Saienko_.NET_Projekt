using System.ComponentModel.DataAnnotations;

    namespace GamingClubApp2.Models
    {
        public class Tag
        {
            public int Id { get; set; }

            [Required]
            public string Name { get; set; }

            public ICollection<News> News { get; set; } = new List<News>();
        }
    }


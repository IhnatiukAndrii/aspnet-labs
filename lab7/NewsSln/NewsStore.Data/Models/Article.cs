using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NewsStore.Models
{
    public class Article
    {
        public long? ArticleID { get; set; }

        [Required(ErrorMessage = "Будь ласка, введіть заголовок статті")]
        public string Title { get; set; } = String.Empty;

        [Required(ErrorMessage = "Будь ласка, введіть опис статті")]
        public string Description { get; set; } = String.Empty;
        
        [Required]
        [Range(0.0, 5.0, ErrorMessage = "Рейтинг має бути від 0.0 до 5.0")]
        [Column(TypeName = "decimal(8, 2)")]
        public decimal Rating { get; set; }
        
        [Required(ErrorMessage = "Будь ласка, введіть категорію")]
        public string Category { get; set; } = String.Empty;

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public int Reactions { get; set; } = 0;
    }
}

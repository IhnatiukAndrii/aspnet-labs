using System.ComponentModel.DataAnnotations.Schema;

namespace NewsStore.Models
{
    public class Article
    {
        public long? ArticleID { get; set; }
        public string Title { get; set; } = String.Empty;
        public string Description { get; set; } = String.Empty;
        
        [Column(TypeName = "decimal(8, 2)")]
        public decimal Rating { get; set; }
        
        public string Category { get; set; } = String.Empty;
    }
}

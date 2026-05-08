using System.ComponentModel.DataAnnotations;

namespace NewsStore.Models
{
    public class Comment
    {
        public int CommentID { get; set; }

        [Required(ErrorMessage = "Будь ласка, введіть текст коментаря")]
        public string Text { get; set; } = string.Empty;

        [Required(ErrorMessage = "Будь ласка, введіть ім'я автора")]
        public string AuthorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Будь ласка, оберіть статтю")]
        public long? ArticleID { get; set; }
        public Article? Article { get; set; }
    }
}

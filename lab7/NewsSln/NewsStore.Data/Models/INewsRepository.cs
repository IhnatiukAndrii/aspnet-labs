namespace NewsStore.Models
{
    public interface INewsRepository
    {
        IQueryable<Article> Articles { get; }
        IQueryable<Comment> Comments { get; }

        void SaveArticle(Article a);
        void DeleteArticle(Article a);
        void SaveComment(Comment c);
        void DeleteComment(Comment c);
    }
}

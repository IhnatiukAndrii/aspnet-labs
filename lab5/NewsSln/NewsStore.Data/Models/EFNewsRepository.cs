namespace NewsStore.Models
{
    public class EFNewsRepository : INewsRepository
    {
        private NewsDbContext context;

        public EFNewsRepository(NewsDbContext ctx)
        {
            context = ctx;
        }

        public IQueryable<Article> Articles => context.Articles;
        public IQueryable<Comment> Comments => context.Comments;

        public void SaveArticle(Article a)
        {
            if (a.ArticleID == 0 || a.ArticleID == null)
            {
                context.Add(a);
            }
            else
            {
                context.Update(a);
            }
            context.SaveChanges();
        }

        public void DeleteArticle(Article a)
        {
            var associatedComments = context.Comments.Where(c => c.ArticleID == a.ArticleID);
            context.Comments.RemoveRange(associatedComments);
            context.Remove(a);
            context.SaveChanges();
        }

        public void SaveComment(Comment c)
        {
            if (c.CommentID == 0)
            {
                context.Add(c);
            }
            else
            {
                context.Update(c);
            }
            context.SaveChanges();
        }

        public void DeleteComment(Comment c)
        {
            context.Remove(c);
            context.SaveChanges();
        }
    }
}

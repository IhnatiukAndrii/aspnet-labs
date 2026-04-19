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
    }
}

namespace NewsStore.Models
{
    public interface INewsRepository
    {
        IQueryable<Article> Articles { get; }
    }
}

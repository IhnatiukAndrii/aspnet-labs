using Microsoft.EntityFrameworkCore;

namespace NewsStore.Models
{
	public class NewsDbContext : DbContext
	{
		public NewsDbContext(DbContextOptions<NewsDbContext> options) : base(options) { }
		public DbSet<Article> Articles => Set<Article>();
		public DbSet<Comment> Comments => Set<Comment>();
	}
}

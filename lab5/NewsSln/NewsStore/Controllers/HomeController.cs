using Microsoft.AspNetCore.Mvc;
using NewsStore.Models;
using NewsStore.Models.ViewModels;
using NewsStore.Infrastructure;

namespace NewsStore.Controllers
{
	public class HomeController : Controller
	{
		private INewsRepository repository;
		public int PageSize = 2;

		public HomeController(INewsRepository repo)
		{
			repository = repo;
		}

		public IActionResult Index(string? category, int articlePage = 1)
			=> View(new ArticlesListViewModel
			{
				Articles = repository.Articles
					.Where(a => category == null || a.Category == category)
					.OrderBy(a => a.ArticleID)
					.Skip((articlePage - 1) * PageSize)
					.Take(PageSize),
				PagingInfo = new PagingInfo
				{
					CurrentPage = articlePage,
					ItemsPerPage = PageSize,
					TotalItems = category == null 
						? repository.Articles.Count() 
						: repository.Articles.Where(e => e.Category == category).Count()
				},
				CurrentCategory = category
			});

		public IActionResult Details(int articleId)
		{
			var article = repository.Articles.FirstOrDefault(a => a.ArticleID == articleId);
			if (article != null)
			{
				var history = HttpContext.Session.GetJson<List<Article>>("history") ?? new List<Article>();
				
				var existing = history.FirstOrDefault(a => a.ArticleID == articleId);
				if (existing != null)
				{
					history.Remove(existing);
				}
				history.Insert(0, article);
				
				if (history.Count > 10)
				{
					history = history.Take(10).ToList();
				}

				HttpContext.Session.SetJson("history", history);
			}

			return View(article);
		}

		public IActionResult History()
		{
			var history = HttpContext.Session.GetJson<List<Article>>("history") ?? new List<Article>();
			return View(history);
		}
	}
}

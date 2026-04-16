using Microsoft.AspNetCore.Mvc;
using NewsStore.Models;
using NewsStore.Models.ViewModels;

namespace NewsStore.Controllers
{
	public class HomeController : Controller
	{
		private INewsRepository repository;
		public int PageSize = 2; // Показуватимемо по 2 статті на сторінку

		public HomeController(INewsRepository repo)
		{
			repository = repo;
		}

		public IActionResult Index(int articlePage = 1)
			=> View(new ArticlesListViewModel
			{
				Articles = repository.Articles
					.OrderBy(a => a.ArticleID)
					.Skip((articlePage - 1) * PageSize)
					.Take(PageSize),
				PagingInfo = new PagingInfo
				{
					CurrentPage = articlePage,
					ItemsPerPage = PageSize,
					TotalItems = repository.Articles.Count()
				}
			});
	}
}

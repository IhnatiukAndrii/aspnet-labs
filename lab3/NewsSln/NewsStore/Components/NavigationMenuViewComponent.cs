using Microsoft.AspNetCore.Mvc;
using NewsStore.Models;

namespace NewsStore.Components
{
    public class NavigationMenuViewComponent : ViewComponent
    {
        private INewsRepository repository;

        public NavigationMenuViewComponent(INewsRepository repo)
        {
            repository = repo;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.SelectedCategory = RouteData?.Values["category"]?.ToString() ?? HttpContext.Request.Query["category"].ToString();
            return View(repository.Articles
                .Select(x => x.Category)
                .Distinct()
                .OrderBy(x => x));
        }
    }
}

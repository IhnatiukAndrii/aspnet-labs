using Microsoft.AspNetCore.Mvc;
using NewsStore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace NewsStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private INewsRepository repository;

        public AdminController(INewsRepository repo)
        {
            repository = repo;
        }

        // --- ARTICLES CRUD ---

        public IActionResult Index() => View(repository.Articles);

        public IActionResult Details(long id)
        {
            var article = repository.Articles
                .Include(a => a.Comments)
                .FirstOrDefault(a => a.ArticleID == id);
            
            if (article == null) return NotFound();
            return View(article);
        }

        public IActionResult Create() => View("Edit", new Article());

        [HttpPost]
        public IActionResult Create(Article article)
        {
            if (ModelState.IsValid)
            {
                repository.SaveArticle(article);
                TempData["message"] = $"{article.Title} було збережено";
                return RedirectToAction("Index");
            }
            return View("Edit", article);
        }

        public IActionResult Edit(long id)
        {
            var article = repository.Articles.FirstOrDefault(a => a.ArticleID == id);
            if (article == null) return NotFound();
            return View(article);
        }

        [HttpPost]
        public IActionResult Edit(Article article)
        {
            if (ModelState.IsValid)
            {
                repository.SaveArticle(article);
                TempData["message"] = $"{article.Title} оновлено";
                return RedirectToAction("Index");
            }
            return View(article);
        }

        [HttpGet]
        public IActionResult Delete(long id)
        {
            var article = repository.Articles.FirstOrDefault(a => a.ArticleID == id);
            if (article == null) return NotFound();
            return View(article);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(long id)
        {
            var article = repository.Articles.FirstOrDefault(a => a.ArticleID == id);
            if (article != null)
            {
                repository.DeleteArticle(article);
                TempData["message"] = $"{article.Title} видалено";
            }
            return RedirectToAction("Index");
        }


        // --- COMMENTS CRUD ---

        public IActionResult Comments() => View(repository.Comments.Include(c => c.Article));

        public IActionResult CommentDetails(int id)
        {
            var comment = repository.Comments.Include(c => c.Article).FirstOrDefault(c => c.CommentID == id);
            if (comment == null) return NotFound();
            return View(comment);
        }

        public IActionResult CreateComment() 
        {
            ViewBag.Articles = repository.Articles.ToList();
            return View("EditComment", new Comment());
        }

        [HttpPost]
        public IActionResult CreateComment(Comment comment)
        {
            if (ModelState.IsValid)
            {
                repository.SaveComment(comment);
                TempData["message"] = "Коментар збережено";
                return RedirectToAction("Comments");
            }
            ViewBag.Articles = repository.Articles.ToList();
            return View("EditComment", comment);
        }

        public IActionResult EditComment(int id)
        {
            var comment = repository.Comments.FirstOrDefault(c => c.CommentID == id);
            if (comment == null) return NotFound();
            ViewBag.Articles = repository.Articles.ToList();
            return View(comment);
        }

        [HttpPost]
        public IActionResult EditComment(Comment comment)
        {
            if (ModelState.IsValid)
            {
                repository.SaveComment(comment);
                TempData["message"] = "Коментар збережено";
                return RedirectToAction("Comments");
            }
            ViewBag.Articles = repository.Articles.ToList();
            return View(comment);
        }

        [HttpGet]
        public IActionResult DeleteComment(int id)
        {
            var comment = repository.Comments.Include(c => c.Article).FirstOrDefault(c => c.CommentID == id);
            if (comment == null) return NotFound();
            return View(comment);
        }

        [HttpPost, ActionName("DeleteComment")]
        public IActionResult DeleteCommentConfirmed(int id)
        {
            var comment = repository.Comments.FirstOrDefault(c => c.CommentID == id);
            if (comment != null)
            {
                repository.DeleteComment(comment);
                TempData["message"] = "Коментар видалено";
            }
            return RedirectToAction("Comments");
        }
    }
}

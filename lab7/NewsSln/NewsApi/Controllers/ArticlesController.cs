using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using NewsStore.Models;
using NewsStore.Models;

namespace NewsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticlesController : ControllerBase
    {
        private INewsRepository repository;

        public ArticlesController(INewsRepository repo)
        {
            repository = repo;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(repository.Articles);
        }

        [HttpGet("{id}")]
        public IActionResult Get(long id)
        {
            var article = repository.Articles.FirstOrDefault(a => a.ArticleID == id);
            if (article == null) return NotFound();
            return Ok(article);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Post([FromBody] Article article)
        {
            if (ModelState.IsValid)
            {
                repository.SaveArticle(article);
                return CreatedAtAction(nameof(Get), new { id = article.ArticleID }, article);
            }
            return BadRequest(ModelState);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Put(long id, [FromBody] Article article)
        {
            if (id != article.ArticleID) return BadRequest();
            if (ModelState.IsValid)
            {
                repository.SaveArticle(article);
                return Ok(article);
            }
            return BadRequest(ModelState);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(long id)
        {
            var article = repository.Articles.FirstOrDefault(a => a.ArticleID == id);
            if (article == null) return NotFound();
            repository.DeleteArticle(article);
            return Ok();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using NewsStore.Models;
using NewsStore.Models;

namespace NewsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private INewsRepository repository;

        public CommentsController(INewsRepository repo)
        {
            repository = repo;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(repository.Comments);
        }

        [HttpPost]
        [Authorize]
        public IActionResult Post([FromBody] Comment comment)
        {
            if (ModelState.IsValid)
            {
                repository.SaveComment(comment);
                return Ok(comment);
            }
            return BadRequest(ModelState);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var comment = repository.Comments.FirstOrDefault(c => c.CommentID == id);
            if (comment == null) return NotFound();
            repository.DeleteComment(comment);
            return Ok();
        }
    }
}

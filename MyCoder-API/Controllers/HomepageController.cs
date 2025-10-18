using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyCoder_API.Data;
using MyCoder_API.Models;

namespace MyCoder_API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class HomepageController : Controller
    {
        private readonly MyCoderDbContext _MyCoderDbContext;
        public HomepageController(MyCoderDbContext MyCoderDbContext)
        {
            _MyCoderDbContext = MyCoderDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllComments()
        {
            var comments = await _MyCoderDbContext.Homepage.ToListAsync();

            return Ok(comments);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetCommentById(Guid id)
        {
            var comment = await _MyCoderDbContext.Homepage.FirstOrDefaultAsync(x => x.id == id);

            if (comment == null)
                return NotFound();

            return Ok(comment);
        }

        [HttpPost]
        public async Task<IActionResult> AddComment([FromBody] homepageComments comment)
        {
            comment.id = Guid.NewGuid();

            await _MyCoderDbContext.Homepage.AddAsync(comment);
            await _MyCoderDbContext.SaveChangesAsync();

            return Ok(comment);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> UpdateComment([FromRoute] Guid id, homepageComments updateComment)
        {
            var comment = await _MyCoderDbContext.Homepage.FindAsync(id);

            if (comment == null)
                return NotFound();

            comment.name = updateComment.name;
            comment.surname = updateComment.surname;
            comment.mail = updateComment.mail;
            comment.comment = updateComment.comment;

            await _MyCoderDbContext.SaveChangesAsync();
            return Ok(comment);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteComment(Guid id)
        {
            var comment = await _MyCoderDbContext.Homepage.FindAsync(id);

            if (comment == null)
                return NotFound();

            _MyCoderDbContext.Homepage.Remove(comment);
            await _MyCoderDbContext.SaveChangesAsync();

            return Ok(comment);
        }
    }
}

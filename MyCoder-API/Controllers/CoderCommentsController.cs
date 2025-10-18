using Microsoft.AspNetCore.Mvc;
using MyCoder_API.Data;
using Microsoft.EntityFrameworkCore;
using MyCoder_API.Models;

namespace MyCoder_API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class CoderCommentsController : Controller
    {

        private readonly MyCoderDbContext _MyCoderDbContext;
        public CoderCommentsController(MyCoderDbContext MyCoderDbContext)
        {
            _MyCoderDbContext = MyCoderDbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddComment([FromBody] coderComments comment)
        {
            comment.id = Guid.NewGuid();

            await _MyCoderDbContext.CoderComments.AddAsync(comment);
            await _MyCoderDbContext.SaveChangesAsync();

            return Ok(comment);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> UpdateComment([FromRoute] Guid id, coderComments updateComment)
        {
            var comment = await _MyCoderDbContext.CoderComments.FindAsync(id);

            if (comment == null)
                return NotFound();

            comment.name = updateComment.name;
            comment.surname = updateComment.surname;
            comment.mail = updateComment.mail;
            comment.phone = updateComment.phone;
            comment.comment = updateComment.comment;

            await _MyCoderDbContext.SaveChangesAsync();

            return Ok(comment);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteComment(Guid id)
        {
            var comment = await _MyCoderDbContext.CoderComments.FindAsync(id);

            if (comment == null)
                return NotFound();

            _MyCoderDbContext.CoderComments.Remove(comment);
            await _MyCoderDbContext.SaveChangesAsync();

            return Ok(comment);
        }

    }
}

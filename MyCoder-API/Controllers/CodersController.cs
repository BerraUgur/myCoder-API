using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyCoder_API.Data;
using MyCoder_API.Models;

namespace MyCoder_API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class CodersController : Controller
    {
        private readonly MyCoderDbContext _MyCoderDbContext;
        public CodersController(MyCoderDbContext MyCoderDbContext)
        {
            _MyCoderDbContext = MyCoderDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCoders()
        {
            var coders = await _MyCoderDbContext.Coders.ToListAsync();

            return Ok(coders);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetCoderById(Guid id)
        {
            var coder = await _MyCoderDbContext.Coders.FirstOrDefaultAsync(x => x.id == id);

            if (coder == null)
                return NotFound();

            coder.comments = _MyCoderDbContext.CoderComments.Where(x => x.coderId == coder.id).ToList();

            return Ok(coder);
        }

        [HttpPost]
        public async Task<IActionResult> AddCoder([FromBody] coder coder)
        {
            coder.id = Guid.NewGuid();

            await _MyCoderDbContext.Coders.AddAsync(coder);
            await _MyCoderDbContext.SaveChangesAsync();

            return Ok(coder);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> UpdateCoder([FromRoute] Guid id, coder updateCoder)
        {
            var coder = await _MyCoderDbContext.Coders.FindAsync(id);

            if (coder == null)
                return NotFound();

            coder.name = updateCoder.name;
            coder.surname = updateCoder.surname;
            coder.explanation = updateCoder.explanation;
            coder.photo = updateCoder.photo;
            coder.mail = updateCoder.mail;
            coder.phone = updateCoder.phone;
            coder.languages = updateCoder.languages;

            await _MyCoderDbContext.SaveChangesAsync();
            return Ok(coder);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteCoder(Guid id)
        {
            var coder = await _MyCoderDbContext.Coders.FindAsync(id);

            if (coder == null)
                return NotFound();

            _MyCoderDbContext.Coders.Remove(coder);
            await _MyCoderDbContext.SaveChangesAsync();

            return Ok(coder);
        }

    }
}

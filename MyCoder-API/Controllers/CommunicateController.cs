using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyCoder_API.Data;
using MyCoder_API.Models;

namespace MyCoder_API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class CommunicateController : Controller
    {
        private readonly MyCoderDbContext _MyCoderDbContext;
        public CommunicateController(MyCoderDbContext MyCoderDbContext)
        {
            _MyCoderDbContext = MyCoderDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCommunicate()
        {
            var communicate = await _MyCoderDbContext.Communicate.ToListAsync();

            return Ok(communicate);
        }

        [HttpPost]
        public async Task<IActionResult> AddCommunicate([FromBody] communicate communicate)
        {
            communicate.id = Guid.NewGuid();

            await _MyCoderDbContext.Communicate.AddAsync(communicate);
            await _MyCoderDbContext.SaveChangesAsync();

            return Ok(communicate);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> UpdateCommunicate([FromRoute] Guid id, communicate updateCommunicate)
        {
            var communicate = await _MyCoderDbContext.Communicate.FindAsync(id);

            if (communicate == null)
                return NotFound();

            communicate.address = updateCommunicate.address;
            communicate.mail = updateCommunicate.mail;
            communicate.phone = updateCommunicate.phone;

            await _MyCoderDbContext.SaveChangesAsync();
            return Ok(communicate);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteCommunicate(Guid id)
        {
            var communicate = await _MyCoderDbContext.Communicate.FindAsync(id);

            if (communicate == null)
                return NotFound();

            _MyCoderDbContext.Communicate.Remove(communicate);
            await _MyCoderDbContext.SaveChangesAsync();

            return Ok(communicate);
        }
    }
}

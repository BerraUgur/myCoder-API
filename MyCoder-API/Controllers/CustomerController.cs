using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyCoder_API.Data;
using MyCoder_API.Models;

namespace MyCoder_API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class CustomerController : Controller
    {
        private readonly MyCoderDbContext _MyCoderDbContext;
        public CustomerController(MyCoderDbContext MyCoderDbContext)
        {
            _MyCoderDbContext = MyCoderDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _MyCoderDbContext.Customers.ToListAsync();

            return Ok(customers);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetCustomerById(Guid id)
        {
            var customer = await _MyCoderDbContext.Customers.FirstOrDefaultAsync(x => x.id == id);

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

        [HttpPost]
        public async Task<IActionResult> AddCustomer([FromBody] customer customer)
        {
            customer.id = Guid.NewGuid();

            await _MyCoderDbContext.Customers.AddAsync(customer);
            await _MyCoderDbContext.SaveChangesAsync();

            return Ok(customer);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> UpdateCustomer([FromRoute] Guid id, customer updateCustomer)
        {
            var customer = await _MyCoderDbContext.Customers.FindAsync(id);

            if (customer == null)
                return NotFound();

            customer.name = updateCustomer.name;
            customer.surname = updateCustomer.surname;
            customer.mail = updateCustomer.mail;
            customer.phone= updateCustomer.phone;
            customer.explanation = updateCustomer.explanation;

            await _MyCoderDbContext.SaveChangesAsync();
            return Ok(customer);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteCustomer(Guid id)
        {
            var customer = await _MyCoderDbContext.Customers.FindAsync(id);

            if (customer == null)
                return NotFound();

            _MyCoderDbContext.Customers.Remove(customer);
            await _MyCoderDbContext.SaveChangesAsync();

            return Ok(customer);
        }
    }
}

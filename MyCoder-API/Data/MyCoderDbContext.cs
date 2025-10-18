using Microsoft.EntityFrameworkCore;
using MyCoder_API.Models;

namespace MyCoder_API.Data
{
    public class MyCoderDbContext : DbContext
    {
        public MyCoderDbContext(DbContextOptions options) : base(options) { }
        public DbSet<coder> Coders { get; set; }
        public DbSet<coderComments> CoderComments { get; set; }
        public DbSet<customer> Customers { get; set; }
        public DbSet<homepageComments> Homepage { get; set; }
        public DbSet<communicate> Communicate { get; set; }
    }
}

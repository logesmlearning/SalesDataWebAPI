using Microsoft.EntityFrameworkCore;
using SalesDataWebAPI.Models;

namespace SalesDataWebAPI
{
    public class ApplicationDBContext: DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options): base (options)
        
        { }
        public DbSet<Sale> sales { get; set; }

    }
}

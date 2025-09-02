using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class BalanceDbContext : DbContext
    {
        public BalanceDbContext(DbContextOptions<BalanceDbContext> options)
            : base(options)
        {
            
        }
    }
}

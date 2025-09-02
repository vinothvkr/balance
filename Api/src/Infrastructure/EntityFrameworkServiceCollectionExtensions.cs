using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;

namespace Infrastructure
{
    public static class EntityFrameworkServiceCollectionExtensions
    {
        public static void AddBalanceDbContext(this IServiceCollection serviceCollection, [NotNull] string connectionString)
        {
            serviceCollection.AddDbContext<BalanceDbContext>(options =>
            {
                options.UseNpgsql(connectionString);
                // Handle NpgSql Legacy Support for `timestamp without timezone` issue
                AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            });
        }
    }
}

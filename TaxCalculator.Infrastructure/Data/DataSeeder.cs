using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using TaxCalculator.Domain.Entities;

namespace TaxCalculator.Infrastructure.Data
{
    public static class DataSeeder
    {
        public static void EnsureSeedData(this IHost host)
        {
            using var scope = host.Services.CreateScope();
            var services = scope.ServiceProvider;
            var context = services.GetRequiredService<TaxDbContext>();
            var logger = services.GetRequiredService<ILogger<TaxDbContext>>();

            try
            {
                if (!context.TaxBands.Any())
                {
                    logger.LogInformation("Seeding initial TaxBands...");

                    context.TaxBands.AddRange(
                        new TaxBand { Id = 1, LowerLimit = 0, UpperLimit = 5000, TaxRate = 0 },
                        new TaxBand { Id = 2, LowerLimit = 5000, UpperLimit = 20000, TaxRate = 20 },
                        new TaxBand { Id = 3, LowerLimit = 20000, UpperLimit = null, TaxRate = 40 }
                    );

                    context.SaveChanges();
                    logger.LogInformation("TaxBands seeded.");
                }
                else
                {
                    logger.LogInformation("TaxBands already exist; skipping seeding.");
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to seed TaxBands.");
                throw;
            }
        }
    }
}
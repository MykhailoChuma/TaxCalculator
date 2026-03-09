using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace TaxCalculator.Infrastructure.Data
{
   public static class MigrationExtensions
   {
      public static void ApplyMigrationsWithRetry(this IHost host)
      {
         using var scope = host.Services.CreateScope();
         var services = scope.ServiceProvider;
         var context = services.GetRequiredService<TaxDbContext>();

         var logger = services.GetRequiredService<ILogger<TaxDbContext>>();
         int retryCount = 0;
         int maxRetries = 10;

         while (retryCount < maxRetries)
         {
            try
            {
               logger.LogInformation("Apply migrations... (Attempt {Count})", retryCount + 1);
               context.Database.Migrate();
               logger.LogInformation("Migrations applied.");
               break;
            }
            catch (Exception ex)
            {
               retryCount++;
               logger.LogWarning("Database is not ready: {Message}. Wait 5 seconds..", ex.Message);

               if (retryCount >= maxRetries) throw;

               Thread.Sleep(5000); 
            }
         }
      }
   }
}







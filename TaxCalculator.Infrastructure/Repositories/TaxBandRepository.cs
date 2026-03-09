using Microsoft.EntityFrameworkCore;
using TaxCalculator.Application.Interfaces;
using TaxCalculator.Domain.Entities;
using TaxCalculator.Infrastructure.Data;

namespace TaxCalculator.Infrastructure.Repositories
{
   public class TaxBandRepository : ITaxBandRepository
   {
      private readonly TaxDbContext _dbContext;

      public TaxBandRepository(TaxDbContext dbContext)
      {
         _dbContext = dbContext;
      }

      public async Task<List<TaxBand>> GetAllAsync()
      {
         return await _dbContext.TaxBands.OrderBy(x => x.LowerLimit).ToListAsync();
      }
   }
}

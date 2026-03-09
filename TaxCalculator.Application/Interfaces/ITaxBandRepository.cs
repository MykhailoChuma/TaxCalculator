using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxCalculator.Domain.Entities;

namespace TaxCalculator.Application.Interfaces
{
   public interface ITaxBandRepository
   {
      Task<List<TaxBand>> GetAllAsync();
   }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxCalculator.Application.DTO;
using TaxCalculator.Domain.Entities;

namespace TaxCalculator.Application.Interfaces
{
   public interface ITaxCalculationStrategy
   {
      Task<SalaryResponse> Calculate(decimal grossAnnual);
   }
}

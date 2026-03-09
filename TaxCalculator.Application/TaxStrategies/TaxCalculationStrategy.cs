using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxCalculator.Application.DTO;
using TaxCalculator.Application.Interfaces;
using TaxCalculator.Domain.Entities;

namespace TaxCalculator.Application.TaxStrategies
{
   public class TaxCalculationStrategy : ITaxCalculationStrategy
   {
      private readonly ITaxBandRepository _repository;

      public TaxCalculationStrategy(ITaxBandRepository repository)
      {
         _repository = repository;
      }
      public async Task<SalaryResponse> Calculate(decimal annualGross)
      {
         decimal tax = 0;
         var taxBands = await _repository.GetAllAsync();

         foreach (var band in taxBands.OrderBy(b => b.LowerLimit))
         {
            if (annualGross <= band.LowerLimit)
            {
               continue;
            }

            decimal taxable = GetTaxableForBand(annualGross, band);

            tax += taxable * band.TaxRate / 100m;
         }

         return new SalaryResponse
         {
            AnnualGross=annualGross,
            AnnualTax = tax,
            AnnualNet = annualGross - tax,
         };
      }

      private decimal GetTaxableForBand(decimal annualGross, TaxBand band)
      {
         var upper = band.UpperLimit ?? annualGross;
         var taxable = Math.Min(annualGross, upper) - band.LowerLimit;
         return taxable;
      }
   }
}

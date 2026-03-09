using TaxCalculator.Application.DTO;
using TaxCalculator.Application.Interfaces;

namespace TaxCalculator.Application.UseCases
{
   public class CalculateSalaryUseCase
   {
      private readonly ITaxCalculationStrategy _strategy;

      public CalculateSalaryUseCase(ITaxCalculationStrategy strategy)
      {
         _strategy = strategy;
      }

      public async Task<SalaryResponse> ExecuteAsync(SalaryRequest request)
      {
         var result = await _strategy.Calculate(request.GrossAnnualSalary);
         return result;
      }
   }
}

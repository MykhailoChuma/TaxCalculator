using FluentAssertions;
using Moq;
using TaxCalculator.Application.DTO;
using TaxCalculator.Application.Interfaces;
using TaxCalculator.Application.UseCases;
using TaxCalculator.Domain.Entities;

namespace TaxCalculator.Tests.UseCases
{
   public class CalculateSalaryUseCaseTests
   {

      /// <summary>
      /// Returns some predefined bands.
      /// </summary>
      /// <returns></returns>
      private List<TaxBand> GetSampleBands()
      {
         return new List<TaxBand>
            {
                new TaxBand { LowerLimit = 0, UpperLimit = 5000, TaxRate = 0 },
                new TaxBand { LowerLimit = 5000, UpperLimit = 20000, TaxRate = 20 },
                new TaxBand { LowerLimit = 20000, UpperLimit = null, TaxRate = 40 }
            };
      }


      [Fact]
      public async Task Execute_ShouldCallStrategy()
      {
         // Arrange
         var mockStrategy = new Mock<ITaxCalculationStrategy>();

         var sampleBands = GetSampleBands();

         //mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(sampleBands);

         var request = new SalaryRequest() { GrossAnnualSalary = 30000 };
         var expectedResponse = new SalaryResponse
         {
            AnnualGross = 30000,
            AnnualTax = 7000,
            AnnualNet = 23000,
         };

         mockStrategy
             .Setup(s => s.Calculate(30000))
             .ReturnsAsync(expectedResponse);

         var useCase = new SalaryCalculateUseCase(mockStrategy.Object);

         // Act
         var result = await useCase.ExecuteAsync(request);

         // Verify strategy was called
         mockStrategy.Verify(s => s.Calculate(30000), Times.Once);
      }
   }
}
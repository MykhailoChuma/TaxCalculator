using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaxCalculator.Application.Interfaces;
using TaxCalculator.Application.TaxStrategies;
using TaxCalculator.Domain.Entities;

namespace TaxCalculator.Tests.Strategies
{
   public class TaxCalculationStrategyTests
   {
      private TaxCalculationStrategy _strategy;
      private Mock<ITaxBandRepository> _repoMock = new Mock<ITaxBandRepository>();
      

      public TaxCalculationStrategyTests()
      {
         _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(GetSampleBands());
         _strategy = new TaxCalculationStrategy(_repoMock.Object);
      }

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
      public async Task Calculate_ShouldReturnZeroValues_ForZeroSalaryAsync()
      {
         var result = await _strategy.Calculate(0);

         Assert.Equal(0, result.AnnualTax);
         Assert.Equal(0, result.AnnualGross);
         Assert.Equal(0, result.AnnualNet);
         Assert.Equal(0, result.MonthlyNet);
      }

      [Fact]
      public async Task Calculate_ShouldReturnZeroTax_For4000Salary()
      {
         var result = await _strategy.Calculate(4000);
         
         Assert.Equal(4000, result.AnnualGross);
         Assert.Equal(0, result.AnnualTax);
         Assert.Equal(4000, result.AnnualNet);
         Assert.InRange(result.MonthlyNet, 333m, 334m);
      }
      [Fact]
      public async Task Calculate_ShouldReturnCorrectTax_For10000Salary()
      {
         var result = await _strategy.Calculate(10000);

         Assert.Equal(1000, result.AnnualTax);
         Assert.Equal(9000, result.AnnualNet);
         Assert.Equal(750, result.MonthlyNet);
      }


      [Fact]
      public async Task Calculate_ShouldReturnCorrectTax_For30000Salary()
      {
         var result = await _strategy.Calculate(30000);

         Assert.Equal(7000, result.AnnualTax);
         Assert.Equal(23000, result.AnnualNet);
         Assert.Equal(2500, result.MonthlyGross);
      }

      [Fact]
      public async Task Calculate_ShouldReturnCorrectTax_For40000Salary()
      {
         var result = await _strategy.Calculate(40000);

         Assert.Equal(11000, result.AnnualTax);
         Assert.Equal(29000, result.AnnualNet);
         Assert.InRange(result.MonthlyNet, 2416m, 2417m);
      }


      [Fact]
      public async Task Calculate_ShouldHandleBandBoundary_For20000Salary()
      {
         var result = await _strategy.Calculate(20000);

         Assert.Equal(3000, result.AnnualTax);
         Assert.Equal(17000, result.AnnualNet);
      }
   }
}

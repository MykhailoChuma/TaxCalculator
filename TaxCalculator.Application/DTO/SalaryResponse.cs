using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxCalculator.Application.DTO
{
   public class SalaryResponse
   {
      public decimal AnnualGross {  get; set; }
      public decimal AnnualNet { get; set; }
      public decimal AnnualTax { get; set; }
      public decimal MonthlyGross => AnnualGross / 12;
      public decimal MonthlyNet => AnnualNet / 12;
      public decimal MonthlyTax => AnnualTax / 12;
   }
}

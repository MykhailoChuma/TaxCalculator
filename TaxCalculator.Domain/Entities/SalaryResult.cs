using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxCalculator.Domain.Entities
{
   public class SalaryResult
   {
      public decimal GrossAnnual { get; set; }
      public decimal NetAnnual { get; set; }
      public decimal TaxAnnual { get; set; }

      public decimal GrossMonthly => GrossAnnual / 12;
      public decimal NetMonthly => NetAnnual / 12;
      public decimal TaxMonthly => TaxAnnual / 12;

   }
}

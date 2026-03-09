using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxCalculator.Domain.Entities
{
   public class TaxBand
   {
      public int Id { get; set; }
      public int LowerLimit { get; set; }
      public int? UpperLimit { get; set; }
      public int TaxRate { get; set; }

      public TaxBand() { }

      public TaxBand(int lowerLimit, int? upperLimit, int taxRate)
      {
         LowerLimit = lowerLimit;
         UpperLimit = upperLimit;
         TaxRate = taxRate;
      }
   }
}

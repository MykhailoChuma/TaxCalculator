using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxCalculator.Application.DTO
{
   public class SalaryRequest
   {
      [Range(0, 1000000)]
      [Description("Annual salary")]
      public decimal GrossAnnualSalary { get; set; }
   }
}

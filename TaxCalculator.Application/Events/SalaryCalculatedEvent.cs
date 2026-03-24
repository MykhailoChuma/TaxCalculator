using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxCalculator.Application.Events
{
   public class SalaryCalculatedEvent
   {
      public int EmployeeId { get; set; }
      public decimal Amount { get; set; }
   }
}

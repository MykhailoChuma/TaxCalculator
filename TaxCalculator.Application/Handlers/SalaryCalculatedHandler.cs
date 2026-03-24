using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TaxCalculator.Application.Events;
using TaxCalculator.Application.Interfaces;

namespace TaxCalculator.Application.Handlers
{
   public class SalaryCalculatedHandler
   {
      private readonly IEventProducer _producer;

      public SalaryCalculatedHandler(IEventProducer producer)
      {
         _producer = producer;
      }

      public async Task Handle(int employeeId, decimal salary)
      {
         var @event = new SalaryCalculatedEvent
         {
            EmployeeId = employeeId,
            Amount = salary
         };

         var message = JsonSerializer.Serialize(@event);

         await _producer.ProduceAsync("salary-calculated", message);
      }
   }
}

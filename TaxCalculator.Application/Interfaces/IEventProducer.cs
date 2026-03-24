using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxCalculator.Application.Interfaces
{
   /// <summary>
   /// Interface for event producer, which will be used to publish events to the message broker  
   /// </summary>
   public interface IEventProducer
   {
      Task ProduceAsync(string topic, string message);
   }
}

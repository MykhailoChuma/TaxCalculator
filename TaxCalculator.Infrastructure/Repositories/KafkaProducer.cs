using Confluent.Kafka;
using TaxCalculator.Application.Interfaces;

public class KafkaProducer : IEventProducer
{
   private readonly IProducer<Null, string> _producer;

   public KafkaProducer()
   {
      var config = new ProducerConfig
      {
         BootstrapServers = "kafka:9092"
      };

      _producer = new ProducerBuilder<Null, string>(config).Build();
   }

   public async Task ProduceAsync(string topic, string message)
   {
      await _producer.ProduceAsync(topic, new Message<Null, string>
      {
         Value = message
      });
   }
}
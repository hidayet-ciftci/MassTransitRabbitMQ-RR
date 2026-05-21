using Consumer.Consumers;
using MassTransit;
using Shared.RequestRespondMessages;

string rabbitMQUri = "amqps://ffchzdhr:5iPStp7e7WD_V6SZiN0nGQSrhbseF69J@moose.rmq.cloudamqp.com/ffchzdhr";

string requestQueue = "request-queue";

IBusControl bus = Bus.Factory.CreateUsingRabbitMq(factory =>
{
    factory.Host(rabbitMQUri);

    factory.ReceiveEndpoint(requestQueue, endpoint =>
    {
        endpoint.Consumer<RequestMessageConsumer>();
    });
});

await bus.StartAsync();

Console.Read();






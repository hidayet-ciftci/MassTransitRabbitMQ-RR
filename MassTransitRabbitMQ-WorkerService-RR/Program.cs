using MassTransit;
using Shared.RequestRespondMessages;

string rabbitMQUri = "amqps://ffchzdhr:5iPStp7e7WD_V6SZiN0nGQSrhbseF69J@moose.rmq.cloudamqp.com/ffchzdhr";
string queueName = "example-queue";
string requestQueue = "request-queue";

IBusControl bus = Bus.Factory.CreateUsingRabbitMq(factory =>
{
    factory.Host(rabbitMQUri);


});


Console.WriteLine("publisher");

await bus.StartAsync();

var request = bus.CreateRequestClient<RequestMessage>(new Uri($"{rabbitMQUri}/{requestQueue}"));

int i = 1;
while (true)
{
    await Task.Delay(500);
    var response = await request.GetResponse<RespondMessage>(new() { MessageNo = i, Text = $"{i}. Request" });
    Console.WriteLine($"Response Recieved : {response.Message.Text}");
    ++i;
}




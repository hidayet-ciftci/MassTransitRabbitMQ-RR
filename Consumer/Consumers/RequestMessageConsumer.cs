using MassTransit;
using Shared.RequestRespondMessages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consumer.Consumers
{
    public class RequestMessageConsumer : IConsumer<RequestMessage>
    {
        public async Task Consume(ConsumeContext<RequestMessage> context)
        {
            //PROCESS işlemler
            Console.WriteLine(context.Message.Text);
            await context.RespondAsync<RespondMessage>(new() { Text = $"{context.Message.MessageNo}, response to request" });
        }
    }
}

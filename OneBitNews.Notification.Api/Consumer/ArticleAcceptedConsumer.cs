//using MassTransit;
//using OneBitNews.Contracts;

//namespace OneBitNews.Notification.Api.Consumer
//{
//    public class ArticleAcceptedConsumer : IConsumer<ArticleAcceptedIntegrationEvent>
//    {
//        public Task Consume(ConsumeContext<ArticleAcceptedIntegrationEvent> context)
//        {
//            Console.WriteLine($"Received: {context.Message.ArticleId}");
//            return Task.CompletedTask;
//        }
//    }
//}

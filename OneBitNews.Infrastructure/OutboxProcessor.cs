using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OneBitNews.Application.Common.Interfaces;
using OneBitNews.Persistence;
using System.Text.Json;

namespace OneBitNews.Infrastructure
{
    public class OutboxProcessor : BackgroundService
    {
        private readonly IServiceProvider _sp;
        public OutboxProcessor(IServiceProvider sp)
        {
            _sp = sp;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _sp.CreateScope();

                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var messages = await db.OutboxMessages
                    .Where(x => x.ProcessedOnUtc == null)
                    .OrderBy(x => x.OccurredOnUtc)
                    .Take(20)
                    .ToListAsync(stoppingToken);

                foreach (var msg in messages)
                {
                    try
                    {
                        var eventType = Type.GetType(msg.Type);
                        if (eventType == null)
                            continue;

                        var @event = JsonSerializer.Deserialize(msg.Payload, eventType);

                        var handlerType = typeof(IIntegrationEventHandler<>).MakeGenericType(eventType);
                        var handlers = scope.ServiceProvider.GetServices(handlerType);
          
                        foreach (var handler in handlers)
                        {
                            var method = handlerType.GetMethod("HandleAsync");

                            await (Task)method!.Invoke(handler, new[] { @event!, stoppingToken })!;
                        }


                        msg.ProcessedOnUtc = DateTime.UtcNow;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[OUTBOX ERROR] {ex.Message}");
                        // retry logic could be implemented here, e.g. increment a retry count and set a next retry time
                    }
                }
                await db.SaveChangesAsync(stoppingToken);
               await Task.Delay(2000, stoppingToken);
            }
        }
    }
}
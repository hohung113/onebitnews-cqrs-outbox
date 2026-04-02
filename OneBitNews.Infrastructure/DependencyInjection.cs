using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OneBitNews.Application.Common.Interfaces;
using OneBitNews.Domain.Modules.Articles.Events;
using OneBitNews.Infrastructure.ReadModelSync;
using OneBitNews.Persistence;

namespace OneBitNews.Infrastructure
{
    public static class DependencyInjections
    {
        public static IServiceCollection Infrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Write DB
            services.AddDbContext<AppDbContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("WriteDb")));

            // Read DB
            services.AddDbContext<ReadDbContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("ReadDb")));

            services.AddScoped<IReadDbConnectionFactory, ReadDbConnectionFactory>();

            // Event Sync Data To DB Read
            services.AddScoped<IIntegrationEventHandler<ArticleCreatedEvent>, ArticleCreatedEventHandler>();
            services.AddScoped<IIntegrationEventHandler<ArticleSubmittedEvent>, ArticleSubmitedEventHandler>();
            return services;
        }
    }
}

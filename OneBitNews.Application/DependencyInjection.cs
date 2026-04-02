using Microsoft.Extensions.DependencyInjection;
using OneBitNews.Application.Behaviors;
using OneBitNews.Application.Common.ExternalServcies;
using OneBitNews.Application.Common.Interfaces;
using OneBitNews.Application.Modules.Articles.Commands;
using OneBitNews.Application.Modules.Articles.EventHandlers;
using OneBitNews.Application.Modules.Articles.Validators;
using OneBitNews.Domain.Modules.Articles.Events;

namespace OneBitNews.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

            services.AddScoped<IIntegrationEventHandler<ArticleSubmittedEvent>, ArticleSubmittedEventHandler>();
            services.AddScoped<IEmailService, FakeEmailService>();
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));



            // Validator
            services.AddScoped<IValidator<CreateArticleCommand>, CreateArticleValidator>();
            services.AddScoped<IValidator<SubmitArticleCommand>, SubmitArticleCommandValidator>();
            return services;
        }
    }
}

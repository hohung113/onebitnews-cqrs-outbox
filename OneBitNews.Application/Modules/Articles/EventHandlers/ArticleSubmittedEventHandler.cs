using Microsoft.Extensions.Logging;
using OneBitNews.Application.Common.ExternalServcies;
using OneBitNews.Application.Common.Interfaces;
using OneBitNews.Domain.Modules.Articles.Events;

namespace OneBitNews.Application.Modules.Articles.EventHandlers
{
    public class ArticleSubmittedEventHandler
        : IIntegrationEventHandler<ArticleSubmittedEvent>
    {
        private readonly ILogger<ArticleSubmittedEventHandler> _logger;
        private readonly IEmailService _emailService;

        public ArticleSubmittedEventHandler(
            ILogger<ArticleSubmittedEventHandler> logger,
            IEmailService emailService)
        {
            _logger = logger;
            _emailService = emailService;
        }

        public async Task HandleAsync(
            ArticleSubmittedEvent notification,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Article {ArticleId} - '{Title}' has been submitted. Starting notification process...",
                notification.ArticleId,
                notification.Title);

            // 1. Gửi email cho Editor
            await _emailService.SendToEditorAsync(
                subject: $"New Article Submitted: {notification.Title}",
                body: $"Article ID: {notification.ArticleId} is ready for review.",
                cancellationToken);

            _logger.LogInformation("\u001b[32;1m✅ Email sent to Editor\u001b[0m");

            // 2. Gửi email cho Author
            await _emailService.SendToAuthorAsync(
                subject: "Article Submitted Successfully",
                body: $"Your article '{notification.Title}' has been submitted for review.",
                cancellationToken);

            _logger.LogInformation("\u001b[32;1m✅ Email sent to Author\u001b[0m");

            // 3. Fake delay
            await Task.Delay(1000, cancellationToken);

            // 4. Các tác vụ khác (nếu có)

            _logger.LogInformation(
                $"\u001b[32;1m✅ All notifications completed for Article {notification.ArticleId}\u001b[0m");
        }
    }
}

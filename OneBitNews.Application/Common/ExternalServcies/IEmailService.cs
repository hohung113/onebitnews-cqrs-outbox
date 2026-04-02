using Microsoft.Extensions.Logging;

namespace OneBitNews.Application.Common.ExternalServcies
{
    public interface IEmailService
    {
        Task SendToEditorAsync(string subject, string body, CancellationToken cancellationToken);
        Task SendToAuthorAsync(string subject, string body, CancellationToken cancellationToken);
    }
    public class FakeEmailService : IEmailService
    {
        private readonly ILogger<FakeEmailService> _logger;

        public FakeEmailService(ILogger<FakeEmailService> logger)
        {
            _logger = logger;
        }

        public async Task SendToEditorAsync(string subject, string body, CancellationToken cancellationToken)
        {
            _logger.LogInformation("📧 [FAKE EMAIL] To: editor@onebitnews.com");
            _logger.LogInformation("   Subject: {Subject}", subject);
            _logger.LogInformation("   Body: {Body}", body);

       
            await Task.Delay(500, cancellationToken);
        }

        public async Task SendToAuthorAsync(string subject, string body, CancellationToken cancellationToken)
        {
            _logger.LogInformation("📧 [FAKE EMAIL] To: author@onebitnews.com");
            _logger.LogInformation("   Subject: {Subject}", subject);
            _logger.LogInformation("   Body: {Body}", body);

            await Task.Delay(500, cancellationToken);
        }
    }

}

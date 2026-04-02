using Microsoft.EntityFrameworkCore;
using OneBitNews.Application.Common.Interfaces;
using OneBitNews.Domain.Modules.Articles.Events;
using OneBitNews.Persistence;

namespace OneBitNews.Infrastructure.ReadModelSync
{
    public class ArticleSubmitedEventHandler
            : IIntegrationEventHandler<ArticleSubmittedEvent>
    {
        private readonly ReadDbContext _db;

        public ArticleSubmitedEventHandler(ReadDbContext db)
        {
            _db = db;
        }
        public async Task HandleAsync(ArticleSubmittedEvent evt, CancellationToken ct)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[INFO] Handling sync data ArticleSubmittedEvent start.");
            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync($@"
                UPDATE Articles
                SET CurrentStage = {1}
                WHERE Id = {evt.ArticleId}
            ");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
            Console.WriteLine("[INFO] Handling sync data ArticleSubmittedEvent end.");
        }

    }
}

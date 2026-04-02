using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OneBitNews.Application.Common.Interfaces;
using OneBitNews.Domain.Modules.Articles.Events;
using OneBitNews.Persistence;

namespace OneBitNews.Infrastructure.ReadModelSync
{
    public class ArticleCreatedEventHandler
            : IIntegrationEventHandler<ArticleCreatedEvent>
    {
        private readonly ReadDbContext _db;

        public ArticleCreatedEventHandler(ReadDbContext db)
        {
            _db = db;
        }

        public async Task HandleAsync(ArticleCreatedEvent evt, CancellationToken ct)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\"[INFO] Handling sync data ArticleCreatedEvent start.");
            Console.ResetColor();

            var sql = @"
                        INSERT INTO Articles
                        (
                            Id,
                            Title,
                            Type,
                            Scope,
                            JournalId,
                            AuthorId,
                            CurrentStage
                        )
                        VALUES
                        (
                            @Id,
                            @Title,
                            @Type,
                            @Scope,
                            @JournalId,
                            @AuthorId,
                            @CurrentStage
                        )
                    ";

            try
            {
                await _db.Database.ExecuteSqlInterpolatedAsync($@"
                        INSERT INTO Articles
                        (
                            Id,
                            Title,
                            Type,
                            Scope,
                            JournalId,
                            AuthorId,
                            CurrentStage
                        )
                        VALUES
                        (
                            {evt.Id},
                            {evt.Title},
                            {(int)evt.Type},
                            {evt.Scope},
                            {evt.JournalId},
                            {evt.AuthorId},
                            {0}
                        )
                    ");
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                Console.WriteLine(ex.Message);
                // duplicate → ignore (idempotent)
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\"[INFO] Handling sync data ArticleCreatedEvent end.");
            Console.ResetColor();
        }
    }
}
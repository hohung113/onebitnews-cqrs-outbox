using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using OneBitNews.Domain;
using OneBitNews.Domain.Modules.Articles.Entities;
using OneBitNews.Domain.Modules.Journals.Entities;
using OneBitNews.Domain.Modules.Users.Entities;
using System.Text.Json;

namespace OneBitNews.Persistence
{
    public class ReadDbContext : DbContext
    {
        public DbSet<Article> Articles => Set<Article>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Journal> Journals => Set<Journal>();
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

        public ReadDbContext(DbContextOptions<ReadDbContext> options)
            : base(options) { }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var domainEvents = ChangeTracker
                .Entries<BaseEntity>()
                .Select(x => x.Entity)
                .SelectMany(x => x.DomainEvents)
                .ToList();

            var result = await base.SaveChangesAsync(cancellationToken);

            if (domainEvents.Any())
            {
                var outboxMessages = domainEvents.Select(e => new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    OccurredOnUtc = DateTime.UtcNow,
                    Type = e.GetType().FullName!,
                    Payload = JsonSerializer.Serialize(e)
                }).ToList();

                OutboxMessages.AddRange(outboxMessages);
                await base.SaveChangesAsync(cancellationToken);
            }

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
                entry.Entity.ClearDomainEvents();

            return result;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Ignore<ArticleContribution>();
            modelBuilder.Ignore<ArticleParticipant>();
            modelBuilder.Ignore<ArticleStageAudit>();
            modelBuilder.Ignore<Review>();

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReadDbContext).Assembly);
        }
    }
}

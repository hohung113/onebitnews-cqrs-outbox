using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using OneBitNews.Domain.Modules.Articles.Entities;
using OneBitNews.Domain.Modules.Journals.Entities;
using OneBitNews.Domain.Modules.Users.Entities;
using OneBitNews.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OneBitNews.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<Article> Articles => Set<Article>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Journal> Journals => Set<Journal>();
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Collect domain events from tracked entities BEFORE any changes are saved
            var domainEvents = ChangeTracker
                .Entries<BaseEntity>()
                .Select(x => x.Entity)
                .SelectMany(x => x.DomainEvents)
                .ToList();

            // If there are domain events, convert them to OutboxMessages and add to the DbSet
            if (domainEvents.Any())
            {
                var outboxMessages = domainEvents.Select(e => new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    OccurredOnUtc = DateTime.UtcNow,
                    Type = e.GetType().AssemblyQualifiedName!,
                    Payload = JsonSerializer.Serialize(e)
                }).ToList();

                // Add to the DbSet – these will be saved in the same transaction as the main changes
                OutboxMessages.AddRange(outboxMessages);
            }

            // Single SaveChanges call ensures atomicity: either all changes (including outbox) succeed or none
            var result = await base.SaveChangesAsync(cancellationToken);

            // After successful save, clear domain events from the entities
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

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}

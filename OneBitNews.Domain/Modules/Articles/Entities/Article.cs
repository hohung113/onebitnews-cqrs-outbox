using OneBitNews.Domain.Modules.Articles.Enum;
using OneBitNews.Domain.Modules.Articles.Events;

namespace OneBitNews.Domain.Modules.Articles.Entities
{
    public class Article : BaseEntity
    {
        public string Title { get; private set; } = default!;
        public ArticleType Type { get; private set; }
        public string Scope { get; private set; } = default!;
        public Guid JournalId { get; private set; }
        public ArticleStage CurrentStage { get; private set; }
        public Guid AuthorId { get; private set; }

        private readonly List<ArticleContribution> _contributors = new();
        private readonly List<ArticleParticipant> _participants = new();
        private readonly List<ArticleStageAudit> _stageHistory = new();

        public IReadOnlyCollection<ArticleContribution> Contributors => _contributors.AsReadOnly();
        public IReadOnlyCollection<ArticleParticipant> Participants => _participants.AsReadOnly();
        public IReadOnlyCollection<ArticleStageAudit> StageHistory => _stageHistory.AsReadOnly();

        private Article() { }
        public static Article Create(string title, ArticleType type, string scope, Guid journalId, Guid authorId)
        {
            var article = new Article
            {
                Id = Guid.NewGuid(),
                Title = title,
                Type = type,
                Scope = scope,
                JournalId = journalId,
                AuthorId = authorId,
                CurrentStage = ArticleStage.Draft
            };
            // Push event sync Data
            article.RaiseDomainEvent(new ArticleCreatedEvent(
                article.Id,
                title,
                type,
                scope,
                journalId,
                authorId
            ));

            return article;
        }

        // ===== BUSINESS =====
        public void Submit()
        {
            TransitionTo(ArticleStage.Submitted);
            RaiseDomainEvent(new ArticleSubmittedEvent(Id, Title));
        }
        public void Accept()
        {
            TransitionTo(ArticleStage.Accepted);
            RaiseDomainEvent(new ArticleAcceptedEvent(Id, Title));
        }
        public void Reject(string reason)
        {
            TransitionTo(ArticleStage.Rejected);
            RaiseDomainEvent(new ArticleRejectedEvent(Id, Title, reason));
        }
        public void AddContributor(Guid userId, ContributionArea areas)
        {
            if (_contributors.Any(x => x.UserId == userId))
                throw new InvalidOperationException("Duplicate contributor.");
            _contributors.Add(ArticleContribution.Create(Id, userId, areas));
        }
        public void AddParticipant(Guid userId, ParticipantRole role)
        {
            if (_participants.Any(x => x.UserId == userId && x.Role == role))
                throw new InvalidOperationException("Duplicate participant.");
            if (role == ParticipantRole.Reviewer && _contributors.Any(x => x.UserId == userId))
                throw new InvalidOperationException("Author cannot review own article.");
            _participants.Add(ArticleParticipant.Create(userId, Id, role));
        }

        // ===== PRIVATE =====
        private void TransitionTo(ArticleStage newStage)
        {
            if (!IsValidTransition(CurrentStage, newStage))
                throw new InvalidOperationException(
                    $"Cannot transition from {CurrentStage} to {newStage}.");
            CurrentStage = newStage;
            _stageHistory.Add(ArticleStageAudit.Create(Id, newStage));
        }
        private static bool IsValidTransition(ArticleStage from, ArticleStage to) =>
            (from, to) switch
            {
                (ArticleStage.Draft, ArticleStage.Submitted) => true,
                (ArticleStage.Submitted, ArticleStage.Review) => true,
                (ArticleStage.Review, ArticleStage.Revision) => true,
                (ArticleStage.Review, ArticleStage.Accepted) => true,
                (ArticleStage.Review, ArticleStage.Rejected) => true,
                (ArticleStage.Revision, ArticleStage.Review) => true,
                (ArticleStage.Accepted, ArticleStage.Published) => true,
                _ => false
            };
    }
}

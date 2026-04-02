using OneBitNews.Domain.Modules.Articles.Enum;

namespace OneBitNews.Domain.Modules.Articles.Events
{
    public record ArticleSubmittedEvent(Guid ArticleId, string Title) : IIntegrationEvent; 
    public record ArticleAcceptedEvent(Guid ArticleId, string Title);
    public record ArticleRejectedEvent(Guid ArticleId, string Title, string Reason);
    public record ArticleCreatedEvent(Guid Id, string Title, ArticleType Type, string Scope, Guid JournalId, Guid AuthorId, int CurrentStage = 0) : IIntegrationEvent;
}

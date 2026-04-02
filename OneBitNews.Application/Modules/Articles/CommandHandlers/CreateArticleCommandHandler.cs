using OneBitNews.Application.Modules.Articles.Commands;
using OneBitNews.Domain.Modules.Articles.Entities;
using OneBitNews.Domain.Modules.Articles.Enum;

namespace OneBitNews.Application.Modules.Articles.CommandHandlers
{
    public class CreateArticleCommandHandler
        : IRequestHandler<CreateArticleCommand, Guid>
    {
        private readonly AppDbContext _db;

        public CreateArticleCommandHandler(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Guid> Handle(CreateArticleCommand request, CancellationToken cancellationToken)
        {
            var article = Article.Create(
                request.Title,
                ArticleType.Review,
                request.Scope,
                FakeData.JournalId,
                FakeData.UserId
            );

            _db.Articles.Add(article);
            var a = article.DomainEvents.Count;
            await _db.SaveChangesAsync(cancellationToken);

            return article.Id;
        }
    }
}

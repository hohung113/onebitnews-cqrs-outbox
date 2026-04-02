using OneBitNews.Application.Modules.Articles.Commands;

namespace OneBitNews.Application.Modules.Articles.CommandHandlers
{
    public class AcceptArticleCommandHandler
     : IRequestHandler<AcceptArticleCommand>
    {
        private readonly AppDbContext _db;

        public AcceptArticleCommandHandler(AppDbContext db)
        {
            _db = db;
        }

        public async Task Handle(AcceptArticleCommand request, CancellationToken cancellationToken)
        {
            var article = await _db.Articles
                .FirstOrDefaultAsync(x => x.Id == request.ArticleId, cancellationToken);

            if (article == null)
                throw new Exception("Article not found");

            article.Accept();

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}

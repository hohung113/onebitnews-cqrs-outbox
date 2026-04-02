using OneBitNews.Application.Modules.Articles.Commands;

namespace OneBitNews.Application.Modules.Articles.CommandHandlers
{
    public class RejectArticleCommandHandler
       : IRequestHandler<RejectArticleCommand>
    {
        private readonly AppDbContext _db;

        public RejectArticleCommandHandler(AppDbContext db)
        {
            _db = db;
        }

        public async Task Handle(RejectArticleCommand request, CancellationToken cancellationToken)
        {
            var article = await _db.Articles
                .FirstOrDefaultAsync(x => x.Id == request.ArticleId, cancellationToken);

            if (article == null)
                throw new Exception("Article not found");

            article.Reject(request.Reason);

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}

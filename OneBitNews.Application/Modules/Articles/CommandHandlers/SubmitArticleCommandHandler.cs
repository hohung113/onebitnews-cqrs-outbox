using OneBitNews.Application.Modules.Articles.Commands;


namespace OneBitNews.Application.Modules.Articles.CommandHandlers
{
    public class SubmitArticleCommandHandler
        : IRequestHandler<SubmitArticleCommand>
    {
        private readonly AppDbContext _db;

        public SubmitArticleCommandHandler(AppDbContext db)
        {
            _db = db;
        }

        public async Task Handle(SubmitArticleCommand request, CancellationToken cancellationToken)
        {
            var article = await _db.Articles
                .FirstOrDefaultAsync(x => x.Id == request.ArticleId, cancellationToken);

            if (article == null)
                throw new Exception("Article not found");

            article.Submit();

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}

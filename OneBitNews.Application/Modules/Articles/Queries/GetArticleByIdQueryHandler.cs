using OneBitNews.Application.Modules.Articles.Dto;

namespace OneBitNews.Application.Modules.Articles.Queries
{
    public class GetArticleByIdQueryHandler
       : IRequestHandler<GetArticleByIdQuery, ArticleDto?>
    {
        private readonly ReadDbContext _context;

        public GetArticleByIdQueryHandler(ReadDbContext context)
        {
            _context = context;
        }

        public async Task<ArticleDto?> Handle(GetArticleByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Articles
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new ArticleDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Scope = x.Scope,
                    CurrentStage = (int)x.CurrentStage
                })
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}

using Dapper;
using OneBitNews.Application.Common.Interfaces;
using OneBitNews.Application.Modules.Articles.Dto;

namespace OneBitNews.Application.Modules.Articles.Queries
{
    public class GetArticlesQueryHandler
      : IRequestHandler<GetArticlesQuery, List<ArticleDto>>
    {
        private readonly ReadDbContext _context;
        private readonly IReadDbConnectionFactory _factory;

        public GetArticlesQueryHandler(ReadDbContext context, IReadDbConnectionFactory dbConnectionFactory)
        {
            _context = context;
            _factory = dbConnectionFactory;
        }

        public async Task<List<ArticleDto>> Handle(GetArticlesQuery request, CancellationToken cancellationToken)
        {
            // HYBRID QUERY

            // EF CORE QUERY
            //return await _context.Articles
            //    .AsNoTracking()
            //    .Select(x => new ArticleDto
            //    {
            //        Id = x.Id,
            //        Title = x.Title,
            //        Scope = x.Scope,
            //        CurrentStage = (int)x.CurrentStage
            //    })
            //    .ToListAsync(cancellationToken);

            // Insted of using EF Core, we can use Dapper to execute a raw SQL query
            using var connection = _factory.CreateConnection();

                    var sql = @"
                    SELECT 
                        Id,
                        Title,
                        Scope,
                        CurrentStage
                    FROM Articles
                ";

            var result = await connection.QueryAsync<ArticleDto>(sql);

            return result.ToList();

        }
    }
}

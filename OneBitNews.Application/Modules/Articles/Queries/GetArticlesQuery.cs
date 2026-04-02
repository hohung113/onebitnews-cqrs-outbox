using OneBitNews.Application.Modules.Articles.Dto;

namespace OneBitNews.Application.Modules.Articles.Queries
{
    public record GetArticlesQuery() : IRequest<List<ArticleDto>>;
}

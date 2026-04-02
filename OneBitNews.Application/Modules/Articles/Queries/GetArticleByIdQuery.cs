using OneBitNews.Application.Modules.Articles.Dto;

namespace OneBitNews.Application.Modules.Articles.Queries
{
    public record GetArticleByIdQuery(Guid Id) : IRequest<ArticleDto?>;
}

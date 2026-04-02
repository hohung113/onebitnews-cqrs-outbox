namespace OneBitNews.Application.Modules.Articles.Commands
{
    public record CreateArticleCommand(
        string Title,
        string Scope
    ) : IRequest<Guid>;
}

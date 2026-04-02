using OneBitNews.Application.Modules.Articles.Commands;

namespace OneBitNews.Application.Modules.Articles.Validators
{
    public class SubmitArticleCommandValidator : AbstractValidator<SubmitArticleCommand>
    {
        public SubmitArticleCommandValidator()
        {
            RuleFor(x => x.ArticleId)
                .NotEmpty().WithMessage("Id not correct");
        }
    }
}

using OneBitNews.Application.Modules.Articles.Commands;

namespace OneBitNews.Application.Modules.Articles.Validators
{
    public class CreateArticleValidator : AbstractValidator<CreateArticleCommand>
    {
        public CreateArticleValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title cannot be empty")
                .MaximumLength(200).WithMessage("Title cannot exceed 2000 characters");

            RuleFor(x => x.Scope)
                .NotEmpty().WithMessage("Scope cannot be empty");
        }
    }
}

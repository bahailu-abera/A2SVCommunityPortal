using FluentValidation;

namespace Application.Features.Blogs.Dto.Validators
{
    public class IBlogDtoValidator : AbstractValidator<IBlogDto>
    {
        public IBlogDtoValidator()
        {
            RuleFor(p => p.Title)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();

            RuleFor(p => p.Description)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();
        }
    }
}

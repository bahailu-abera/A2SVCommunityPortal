using Application.Features.Group.Dto;
using FluentValidation;

namespace Application.Features.Groups.Dto.Validators
{
    public class IGroupDtoValidator : AbstractValidator<IGroupDto>
    {
        public IGroupDtoValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();
        }
    }
}

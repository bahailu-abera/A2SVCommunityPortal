using Application.Contracts.Persistence;
using FluentValidation;

namespace Application.Features.Steps.Dto.Validators
{
    public class UpdateStepDtoValidator : AbstractValidator<UpdateStepDto>
    {
        public UpdateStepDtoValidator()
        {
            Include(new IStepDtoValidator());

            RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} is required");
        }
    }
}

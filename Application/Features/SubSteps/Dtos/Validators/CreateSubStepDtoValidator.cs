using FluentValidation;

namespace Application.Features.SubSteps.Dtos.Validators
{
    public class CreateSubStepDtoValidator : AbstractValidator<CreateSubStepDto>
    {
        public CreateSubStepDtoValidator()
        {
            Include(new SubStepDtoValidator());
        }
    }
}

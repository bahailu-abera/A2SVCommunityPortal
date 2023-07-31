using FluentValidation;

namespace Application.Features.SubSteps.Dto.Validators
{
    public class CreateSubStepDtoValidator : AbstractValidator<CreateSubStepDto>
    {
        public CreateSubStepDtoValidator()
        {
            Include(new ISubStepDtoValidator());
        }
    }
}

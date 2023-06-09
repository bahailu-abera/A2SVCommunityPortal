using FluentValidation;

namespace Application.Features.Steps.Dto.Validators
{
    public class CreateStepDtoValidator : AbstractValidator<CreateStepDto>
    {


        public CreateStepDtoValidator()
        {
            Include(new IStepDtoValidator());
        }
    }

}

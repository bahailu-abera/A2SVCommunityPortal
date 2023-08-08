using Application.Contracts.Persistence;
using FluentValidation;

namespace Application.Features.Steps.Dtos.Validators
{
    public class CreateStepDtoValidator : AbstractValidator<CreateStepDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStepDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            Include(new StepDtoValidator());

            RuleFor(s => s.Order)
                .MustAsync(async (o, c) => await _unitOfWork.StepRepository.IsOrderUnique(o))
                .WithMessage("Order must be unique");
        }
    }
}

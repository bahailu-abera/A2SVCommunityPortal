using Application.Contracts.Persistence;

using FluentValidation;

namespace Application.Features.Steps.Dto.Validators
{
    public class CreateStepDtoValidator : AbstractValidator<CreateStepDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStepDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            Include(new IStepDtoValidator());

            RuleFor(s => s.Order)
                .MustAsync(async (O, C) => await _unitOfWork.StepRepository.IsOrderUnique(O))
                .WithMessage("Order must be unique");
        }
    }
}

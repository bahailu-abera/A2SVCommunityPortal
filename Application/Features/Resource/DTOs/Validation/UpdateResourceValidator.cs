using Application.Contracts.Persistence;
using FluentValidation;

namespace Application.Features.Resource.DTOs.Validation
{
    
    public class UpdateResourceValidator : AbstractValidator<UpdateResourceDto>
    {
        public UpdateResourceValidator()
        {
            RuleFor(r => r.Id)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();
            RuleFor(r => r.Title)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();
            
            RuleFor(r => r.Content)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();
            
            RuleFor(r => r.TopicId)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull();
        }
    }
}
using FluentValidation;

namespace Application.Features.Groups.Dto.Validators
{
    public class CreateGroupDtoValidator : AbstractValidator<CreateGroupDto>
    {


        public CreateGroupDtoValidator()
        {
            Include(new IGroupDtoValidator());
        }
    }

}

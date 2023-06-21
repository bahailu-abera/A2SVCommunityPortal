using FluentValidation;

namespace Application.Features.Blogs.Dto.Validators
{
    public class CreateBlogDtoValidator : AbstractValidator<CreateBlogDto>
    {


        public CreateBlogDtoValidator()
        {
            Include(new IBlogDtoValidator());
        }
    }

}

using Application.Features.Common;

namespace Application.Features.Blogs.Dto
{
    public class BlogDto : BaseDto, IBlogDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}

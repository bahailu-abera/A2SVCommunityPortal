namespace Application.Features.Blogs.Dto
{
    public class CreateBlogDto : IBlogDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}

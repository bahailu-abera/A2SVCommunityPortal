using Application.Features.Blogs.Command;
using Application.Features.Blogs.Dto;
using Application.Features.Blogs.Query;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    public class BlogsController : BaseApiController
    {
        [HttpGet] //api/Blogs
        public async Task<IActionResult> GetBlogs()
        {
            return HandleResult(await Mediator.Send(new GetAllBlogQuery()));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetBlog(int id)
        {
            return HandleResult(await Mediator.Send(new GetBlogByIdQuery { Id = id }));
        }

        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateBlog(CreateBlogDto Blog)
        {
            return HandleResult(await Mediator.Send(new CreateBlogCommand { Blog = Blog }));
        }


        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateBlog(UpdateBlogDto Blog)
        {
            return HandleResult(await Mediator.Send(new UpdateBlogCommand { Blog = Blog }));
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleteBlog(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteBlogCommand { Id = id }));
        }
    }
}

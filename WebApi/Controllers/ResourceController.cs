using Application.Features.Resource.CQRS.Commands;
using Application.Features.Resource.CQRS.Queries;
using Application.Features.Resource.Dto;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("/api/resources")]
    public class ResourceController : BaseApiController
    {
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetResources()
        {
            return HandleResult(await Mediator.Send(new GetResources()));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetResourceById(long id)
        {
            return HandleResult(await Mediator.Send(new GetResourceById { Id = id }));
        }

        [HttpPost("topic")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateTopic(CreateTopicDto resourceTopicDto)
        {
            return HandleResult(
                await Mediator.Send(new CreateResourceTopic { ResourceTopic = resourceTopicDto })
            );
        }

        [HttpPost()]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateResource(CreateResourceDto resourceDto)
        {
            return HandleResult(await Mediator.Send(new CreateResource { Resource = resourceDto }));
        }

        [HttpPut("topic")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateTopic(UpdateResourceTopicDto resourceTopicDto)
        {
            return HandleResult(
                await Mediator.Send(
                    new UpdateResourceTopic { UpdateResourceTopicDto = resourceTopicDto }
                )
            );
        }

        [HttpPut()]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateResource(UpdateResourceDto resourceDto)
        {
            return HandleResult(
                await Mediator.Send(new UpdateResource { UpdateResourceDto = resourceDto })
            );
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleteResource(long id)
        {
            return HandleResult(await Mediator.Send(new DeleteResource { Id = id }));
        }

        [HttpDelete("topic/{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleteTopic(long id)
        {
            return HandleResult(await Mediator.Send(new DeleteResourceTopic { Id = id }));
        }
    }
}

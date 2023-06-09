using Application.Features.Groups.Command;
using Application.Features.Groups.Dto;
using Application.Features.Groups.Query;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    public class GroupsController : BaseApiController
    {
        [HttpGet] //api/Groups
        public async Task<IActionResult> GetGroups()
        {
            return HandleResult(await Mediator.Send(new GetAllGroupQuery()));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetGroup(int id)
        {
            return HandleResult(await Mediator.Send(new GetGroupByIdQuery { Id = id }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateGroup(CreateGroupDto Group)
        {
            return HandleResult(await Mediator.Send(new CreateGroupCommand{ Group  = Group }));
        }


        [HttpPut]
        public async Task<IActionResult> UpdateGroup(UpdateGroupDto Group)
        {
            return HandleResult(await Mediator.Send(new UpdateGroupCommand { Group = Group }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleleteGroup(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteGroupCommand { Id = id }));
        }
    }
}

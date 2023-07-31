using Application.Features.Group.Command;
using Application.Features.Group.Dto;
using Application.Features.Group.Query;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("/api/groups")]
    public class GroupsController : BaseApiController
    {
        [HttpGet]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetGroups()
        {
            return HandleResult(await Mediator.Send(new GetAllGroupQuery()));
        }

        [HttpGet("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetGroup(int id)
        {
            return HandleResult(await Mediator.Send(new GetGroupByIdQuery { Id = id }));
        }

        [HttpGet("total-students")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetTotalNumStudentsGroup()
        {
            return HandleResult(await Mediator.Send(new GetTotalNumberOfStudentInGroupQuery { }));
        }

        [HttpGet("group-stat")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetGroupStats()
        {
            return HandleResult(await Mediator.Send(new GetGroupStatsQuery { }));
        }

        [HttpGet("total-group")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetTotalGroups()
        {
            return HandleResult(await Mediator.Send(new GetTotalGroupsQuery { }));
        }

        [HttpGet("mean-capacity")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetMeanCapacityGroups()
        {
            return HandleResult(await Mediator.Send(new GetMeanGroupCapacityQuery { }));
        }

        [HttpPost("add-members")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> AddMembers(AddMembersDto addMembersDto)
        {
            return HandleResult(
                await Mediator.Send(new AddMembersCommand() { AddMembersDto = addMembersDto })
            );
        }

        [HttpPost("auto-fill-members")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> AddMembers(AutoFillMembersDto autoFillMembersDto)
        {
            return HandleResult(
                await Mediator.Send(
                    new AutoFillMembersCommand() { AutoFillMembersDto = autoFillMembersDto }
                )
            );
        }

        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateGroup(CreateGroupDto group)
        {
            return HandleResult(await Mediator.Send(new CreateGroupCommand { Group = group }));
        }

        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateGroup(UpdateGroupDto group)
        {
            return HandleResult(await Mediator.Send(new UpdateGroupCommand { Group = group }));
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleteGroup(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteGroupCommand { Id = id }));
        }
    }
}

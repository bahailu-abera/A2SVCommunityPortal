using Application.Features.Groups.Commands;
using Application.Features.Groups.Dtos;
using Application.Features.Groups.Queries;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("/api/groups")]
    public class GroupController : BaseApiController
    {
        [HttpGet]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetAllGroupsAsync()
        {
            return HandleResult(await Mediator.Send(new GetAllGroupQuery()));
        }

        [HttpGet("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetGroupAsync(int id)
        {
            return HandleResult(await Mediator.Send(new GetGroupByIdQuery { Id = id }));
        }

        [HttpGet("total-students")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetTotalNumStudentsGroupAsync()
        {
            return HandleResult(await Mediator.Send(new GetTotalNumberOfStudentInGroupQuery { }));
        }

        [HttpGet("group-stat")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetGroupStatsAsync()
        {
            return HandleResult(await Mediator.Send(new GetGroupStatsQuery { }));
        }

        [HttpGet("total-group")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetTotalGroupsAsync()
        {
            return HandleResult(await Mediator.Send(new GetTotalGroupsQuery { }));
        }

        [HttpGet("mean-capacity")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> GetMeanCapacityGroupsAsync()
        {
            return HandleResult(await Mediator.Send(new GetMeanGroupCapacityQuery { }));
        }

        [HttpPost("add-members")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> AddMembersAsync(AddMembersDto addMembersDto)
        {
            return HandleResult(
                await Mediator.Send(new AddMembersCommand() { AddMembersDto = addMembersDto })
            );
        }

        [HttpPost("auto-fill-members")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> AddMembersAsync(AutoFillMembersDto autoFillMembersDto)
        {
            return HandleResult(
                await Mediator.Send(
                    new AutoFillMembersCommand() { AutoFillMembersDto = autoFillMembersDto }
                )
            );
        }

        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateGroupAsync(CreateGroupDto group)
        {
            return HandleResult(await Mediator.Send(new CreateGroupCommand { Group = group }));
        }

        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateGroupAsync(UpdateGroupDto group)
        {
            return HandleResult(await Mediator.Send(new UpdateGroupCommand { Group = group }));
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleteGroupAsync(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteGroupCommand { Id = id }));
        }
    }
}

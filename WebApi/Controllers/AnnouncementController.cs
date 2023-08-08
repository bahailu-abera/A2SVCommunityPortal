using Application.Features.Announcements.Commands;
using Application.Features.Announcements.Dtos;
using Application.Features.Announcements.Queries;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/announcements")]
    public class AnnouncementsController : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetAnnouncements()
        {
            return HandleResult(await Mediator.Send(new GetAllAnnouncementQuery()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAnnouncement(int id)
        {
            return HandleResult(await Mediator.Send(new GetAnnouncementByIdQuery { Id = id }));
        }

        [HttpPost]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> CreateAnnouncement(CreateAnnouncementDto announcement)
        {
            return HandleResult(
                await Mediator.Send(new CreateAnnouncementCommand { Announcement = announcement })
            );
        }

        [HttpPut]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> UpdateAnnouncement(UpdateAnnouncementDto announcement)
        {
            return HandleResult(
                await Mediator.Send(new UpdateAnnouncementCommand { Announcement = announcement })
            );
        }

        [HttpDelete("{id}")]
        [Authorize("AdminOnly")]
        public async Task<IActionResult> DeleteAnnouncement(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteAnnouncementCommand { Id = id }));
        }
    }
}

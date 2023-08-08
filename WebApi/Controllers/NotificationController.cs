using System.Security.Claims;

using Application.Features.Groups.Commands;
using Application.Features.Notifications.Queries;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Authorize]
    [Route("/api/notification")]
    public class NotificationsController : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetNotifications(
            [FromQuery] int pageNumber = 1,
            int pageSize = 10
        )
        {
            string userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return HandleResult(
                await Mediator.Send(
                    new GetAllNotificationQuery()
                    {
                        UserId = userId,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    }
                )
            );
        }

        [HttpPost]
        public async Task<IActionResult> ReadAllNotifications()
        {
            string userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return HandleResult(
                await Mediator.Send(new ReadAllNotificationsCommand() { UserId = userId })
            );
        }
    }
}

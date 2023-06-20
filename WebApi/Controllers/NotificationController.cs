using System.Security.Claims;
using Application.Features.Notification.Command;
using Application.Features.Notification.Dto;
using Application.Features.Notification.Query;
using Application.Features.Notifications.Command;
using Application.Features.Notifications.Dto;
using Application.Features.Notifications.Query;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    public class NotificationsController : BaseApiController
    {
        // [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetNotifications()
        {
            // var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userId = "e6c52d57-24b6-4524-be10-eb7bce4d3217";
            return HandleResult(await Mediator.Send(new GetAllNotificationQuery() { UserId = userId }));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetNotification(int id)
        {
            return HandleResult(await Mediator.Send(new GetNotificationByIdQuery { Id = id }));
        }
        
        //TODO: Only for show case
        [HttpPost]
        public async Task<IActionResult> CreateNotification(CreateNotificationDto notification)
        {
            return HandleResult(await Mediator.Send(new CreateNotificationCommand { Notification = notification }));
        }


        // [HttpPut]
        // public async Task<IActionResult> UpdateNotification(UpdateNotificationDto Notification)
        // {
        //     return HandleResult(await Mediator.Send(new UpdateNotificationCommand { Notification = Notification }));
        // }

        // [HttpDelete("{id}")]
        // public async Task<IActionResult> DeleleteNotification(int id)
        // {
        //     return HandleResult(await Mediator.Send(new DeleteNotificationCommand { Id = id }));
        // }
    }
}

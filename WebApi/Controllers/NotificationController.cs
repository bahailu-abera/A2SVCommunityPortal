using System.Security.Claims;
using Application.Features.Group.Command;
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
    
    [Authorize]
    public class NotificationsController : BaseApiController
    {
        
        [HttpGet]
        public async Task<IActionResult> GetNotifications()
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return HandleResult(await Mediator.Send(new GetAllNotificationQuery() { UserId = userId }));
        }

        // [HttpGet("{id}")]
        // public async Task<IActionResult> GetNotification(int id)
        // {
        //     return HandleResult(await Mediator.Send(new GetNotificationByIdQuery { Id = id }));
        // }
        
        // [HttpPost]
        // public async Task<IActionResult> CreateNotification(CreateNotificationDto notification)
        // {
        //     return HandleResult(await Mediator.Send(new CreateNotificationCommand { Notification = notification }));
        // }
        
        [HttpPost]
        public async Task<IActionResult> ReadAllNotifications()
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return HandleResult(await Mediator.Send(new ReadAllNotificationsCommand() { UserId = userId }));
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

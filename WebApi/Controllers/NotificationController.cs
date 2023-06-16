using Application.Features.Notifications.Command;
using Application.Features.Notifications.Dto;
using Application.Features.Notifications.Query;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    public class NotificationsController : BaseApiController
    {
        [HttpGet] //api/Notifications
        public async Task<IActionResult> GetNotifications()
        {
            return HandleResult(await Mediator.Send(new GetAllNotificationQuery()));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetNotification(int id)
        {
            return HandleResult(await Mediator.Send(new GetNotificationByIdQuery { Id = id }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateNotification(CreateNotificationDto Notification)
        {
            return HandleResult(await Mediator.Send(new CreateNotificationCommand { Notification = Notification }));
        }


        [HttpPut]
        public async Task<IActionResult> UpdateNotification(UpdateNotificationDto Notification)
        {
            return HandleResult(await Mediator.Send(new UpdateNotificationCommand { Notification = Notification }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleleteNotification(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteNotificationCommand { Id = id }));
        }
    }
}

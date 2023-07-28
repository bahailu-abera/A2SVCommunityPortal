using Application.Features.ApplicationEntities.Command;
using Application.Features.ApplicationEntities.Dto;
using Application.Features.ApplicationEntities.Query;

using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/applications")]
    public class ApplicationEntityController : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetRates()
        {
            return HandleResult(await Mediator.Send(new GetAllApplicationQuery()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetApplication(int id)
        {
            return HandleResult(await Mediator.Send(new GetApplicationByIdQuery { Id = id }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateApplication(CreateApplicationDto Application)
        {
            return HandleResult(
                await Mediator.Send(new CreateApplicationCommand { Application = Application })
            );
        }

        [HttpPut]
        public async Task<IActionResult> UpdateApplication(UpdateApplicationDto Application)
        {
            return HandleResult(
                await Mediator.Send(new UpdateApplicationCommand { Application = Application })
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApplication(int id)
        {
            return HandleResult(await Mediator.Send(new DeleteApplicationCommand { Id = id }));
        }
    }
}

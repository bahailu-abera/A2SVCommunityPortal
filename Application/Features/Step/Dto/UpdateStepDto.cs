using Application.Features.Common;

namespace Application.Features.Steps.Dto
{
    public class UpdateStepDto : BaseDto, IStepDto
    {
        public string StepName { get ; set ; }
        public string Description { get ; set ; }
    }
}

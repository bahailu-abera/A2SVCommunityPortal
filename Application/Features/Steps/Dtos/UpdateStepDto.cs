using Application.Features.Common;

namespace Application.Features.Steps.Dtos
{
    public class UpdateStepDto : BaseDto, IStepDto
    {
        public string StepName { get; set; }
        public int Order { get; set; }
        public bool IsCompleted { get; set; }
        public string Description { get; set; }
    }
}

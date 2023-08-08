using Application.Features.Common;

namespace Application.Features.SubSteps.Dtos
{
    public class UpdateSubStepDto : BaseDto, ISubStepDto
    {
        public string SubStepName { get; set; }
        public long MainStepId { get; set; }
        public int Order { get; set; }
        public string Description { get; set; }
        public string ConstraintSpecification { get; set; }
    }
}

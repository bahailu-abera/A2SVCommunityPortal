using Application.Features.SubSteps.Dtos;

namespace Application.Features.Steps.Dtos
{
    public class StepDto
    {
        public long Id { get; set; }
        public int Order { get; set; }
        public string StepName { get; set; }
        public string Description { get; set; }
        public List<SubStepDto> SubSteps { get; set; }
    }
}

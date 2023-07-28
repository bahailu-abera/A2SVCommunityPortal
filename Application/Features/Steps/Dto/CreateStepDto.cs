namespace Application.Features.Steps.Dto
{
    public class CreateStepDto : IStepDto
    {
        public string StepName { get; set; }
        public int Order { get; set; }
        public string Description { get; set; }
    }
}

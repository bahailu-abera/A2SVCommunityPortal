namespace Application.Features.Progresses.Dtos
{
    public class StepProgressDto
    {
        public long Id { get; set; }
        public int Order { get; set; }
        public string StepName { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { set; get; }
        public List<SubStepProgressDto> SubSteps { get; init; } = new();
    }
}

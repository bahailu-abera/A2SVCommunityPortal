namespace Application.Features.Progress.Dto
{
    public class StepProgressDto
    {
        public long Id { get; set; }
        public int Order { get; set; }
        public string StepName { get; set; }
        public string Description { get; set; }
        public bool isCompleted { set; get; }
        public List<SubStepProgressDto> SubSteps { get; init; } = new();
    }
}

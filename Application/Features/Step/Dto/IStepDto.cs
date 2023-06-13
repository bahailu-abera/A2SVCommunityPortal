namespace Application.Features.Steps.Dto
{
    public interface IStepDto
    {
        public string StepName { get; set; }
        public int Order { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
    }
}

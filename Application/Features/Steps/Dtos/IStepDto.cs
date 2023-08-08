namespace Application.Features.Steps.Dtos
{
    public interface IStepDto
    {
        public string StepName { get; set; }
        public int Order { get; set; }
        public string Description { get; set; }
    }
}

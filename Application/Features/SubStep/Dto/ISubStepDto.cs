namespace Application.Features.SubSteps.Dto
{
    public interface ISubStepDto
    {
        public string SubStepName { get; set; }
        public long MainStepId { get; set; }
        public string Description { get; set; }
    }
}

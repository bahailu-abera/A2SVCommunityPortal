namespace Application.Features.SubSteps.Dto
{
    public class CreateSubStepDto : ISubStepDto
    {
        public string SubStepName { get; set; }
        public long MainStepId { get; set; }
        public int Order { get; set; }
        public string Description { get; set; }
        public string ConstraintSpecification { get; set; }
    }
}

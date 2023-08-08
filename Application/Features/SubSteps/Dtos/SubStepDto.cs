namespace Application.Features.SubSteps.Dtos
{
    public class SubStepDto
    {
        public long Id { get; set; }
        public string SubStepName { get; set; }
        public int Order { get; set; }
        public long MainStepId { get; set; }
        public string Description { get; set; }
        public string ConstraintSpecification { get; set; }
    }
}

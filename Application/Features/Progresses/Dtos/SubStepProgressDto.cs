namespace Application.Features.Progresses.Dtos
{
    public class SubStepProgressDto
    {
        public long Id { get; set; }
        public string SubStepName { get; set; }
        public int Order { get; set; }
        public long MainStepId { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
    }
}

using Domain.Common;

namespace Domain
{
    public class Step: BaseEntity
    {
        public string StepName { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
        public bool IsCompleted { get; set; } = false;
        public List<SubStep> SubSteps { get; set; }
        public Step()
        {
            SubSteps = new List<SubStep>();
        }
    }
}

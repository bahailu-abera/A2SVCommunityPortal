using Domain.Common;

namespace Domain.Entities
{
    public class Step : BaseEntity
    {
        public string StepName { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
        public List<SubStep> SubSteps { get; set; }

        public Step()
        {
            SubSteps = new List<SubStep>();
        }
    }
}

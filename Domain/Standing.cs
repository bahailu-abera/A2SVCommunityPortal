
using Domain.Common;

namespace Domain
{
    public class Standing : BaseEntity
    {
        public int Rank { get; set; }
        public int QuestionsSolved { get; set; } 
    }
}
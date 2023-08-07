using Domain.Entities;

namespace Application.Contracts.Infrastructure
{
    public interface ISubStepConstraintSpecificationEvaluator
    {
        Task<bool> EvaluateAsync(string subStepConstraintSpecification, QueryableUserInfo userInfo);
    }
}

using Application.Contracts.Infrastructure;
using Domain.Entities;
using MoonSharp.Interpreter;

namespace Infrastructure
{
    public class SubStepConstraintSpecificationEvaluator : ISubStepConstraintSpecificationEvaluator
    {
        private readonly Script _script;

        public SubStepConstraintSpecificationEvaluator()
        {
            // Create a new script with no modules loaded for security reasons
            _script = new Script(CoreModules.None);
        }

        public Task<bool> EvaluateAsync(
            string subStepConstraintSpecification,
            QueryableUserInfo userInfo
        )
        {
            // Set the value of the variables in the script
            _script.Globals["NumberOfContestsParticipatedIn"] =
                userInfo.NumberOfContestsParticipatedIn;
            _script.Globals["IsProfileComplete"] = userInfo.IsProfileComplete;
            _script.Globals["IsInWaitList"] = userInfo.IsInWaitList;
            _script.Globals["IsAcceptedInWaitList"] = userInfo.IsAcceptedInWaitList;

            // Evaluate the subStepConstraintSpecification
            var res = _script.DoString("return " + subStepConstraintSpecification);

            return Task.FromResult(res.Boolean);
        }
    }
}

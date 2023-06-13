
using Application.Contracts.Persistence;
using Domain;
using Moq;

namespace Application.UnitTest.Mocks
{
    public static class MockStepRepository
    {
        public static Mock<IStepRepository> GetTaskRepository()
        {
            var mockRepo = new Mock<IStepRepository>();

            var steps = new List<Step>
            {
                new Step
                {
                    Id = 1,
                    StepName = "Account creation",
                    Order = 1,
                    Description = "The user create the community portal site account",
                    SubSteps = new List<SubStep>
                    {
                        new SubStep
                        {
                            Id = 1,
                            SubStepName = "SignUp",
                            MainStepId = 1,
                            Order = 1,
                            Description = "The user must sign up"
                        },

                        new SubStep
                        {
                            Id = 2,
                            SubStepName = "Codeforce handle",
                            MainStepId = 1,
                            Order = 2,
                            Description = "The user provide codeforce handle"
                        },

                        new SubStep
                        {
                            Id = 3,
                            SubStepName = "Leetcode handle",
                            MainStepId = 1,
                            Order = 3,
                            Description = "The user provide Leetcode handle"
                        }
                    }
                },

                new Step
                {
                    Id = 2,
                    StepName = "Take contest",
                    Order = 2,
                    Description = "The user takes contests",
                    SubSteps = new List<SubStep>
                    {
                        new SubStep
                        {
                            Id = 6,
                            SubStepName = "Contest1",
                            MainStepId = 2,
                            Order = 1,
                            Description = "The user must take the first contest"
                        },

                        new SubStep
                        {
                            Id = 7,
                            SubStepName = "contest2",
                            MainStepId = 2,
                            Order = 2,
                            Description = "The user must take the second contest"
                        },
                    }
                }
            };

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(steps.Select(s => new Step
            {
                Id = s.Id,
                StepName = s.StepName,
                Description = s.Description,
                Order = s.Order
            }));

            mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<long>())).ReturnsAsync((long Id) =>
            {
                var step = steps.FirstOrDefault((r) => r.Id == Id);

                if (step != null)
                {
                    return new Step
                    {
                        Id = step.Id,
                        StepName = step.StepName,
                        Description = step.Description,
                        Order = step.Order
                    };
                }

                return step;
            });

            mockRepo.Setup(r => r.GetByIdWithSubStepsAsync(It.IsAny<long>())).ReturnsAsync((long Id) =>
            {
                return steps.FirstOrDefault((r) => r.Id == Id);
            });

            mockRepo.Setup(r => r.GetAllStepsWithSubStepsAsync()).ReturnsAsync(steps);

            mockRepo.Setup(r => r.AddAsync(It.IsAny<Step>())).ReturnsAsync((Step task) =>
            {
                task.Id = steps.Count + 1;
                steps.Add(task);

                return task;
            });

            mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Step>())).Callback((Step task) =>
            {
                var newTasks = steps.Where((r) => r.Id != task.Id);
                steps = newTasks.ToList();
                steps.Add(task);
            });

            mockRepo.Setup(r => r.DeleteAsync(It.IsAny<Step>())).Callback((Step task) =>
            {
                steps.Remove(task);
            });

            mockRepo.Setup(r => r.Exists(It.IsAny<long>())).ReturnsAsync((long Id) =>
            {
                return steps.FirstOrDefault((r) => r.Id == Id) != null;
            });

            return mockRepo;
        }
    }
}

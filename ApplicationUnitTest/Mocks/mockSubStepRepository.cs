
using Application.Contracts.Persistence;
using Domain;
using Moq;

namespace Application.UnitTest.Mocks
{
    public static class MockSubStepRepository
    {
        public static Mock<ISubStepRepository> GetTaskRepository()
        {
            var mockRepo = new Mock<ISubStepRepository>();

            var subSteps = new List<SubStep>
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
            };

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(subSteps);

            mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<long>())).ReturnsAsync((long Id) =>
            {
                return subSteps.FirstOrDefault((r) => r.Id == Id);
            });

            mockRepo.Setup(r => r.Exists(It.IsAny<long>())).ReturnsAsync((long Id) =>
            {
                return subSteps.FirstOrDefault((r) => r.Id == Id) != null;
            });

            mockRepo.Setup(r => r.AddAsync(It.IsAny<SubStep>())).ReturnsAsync((SubStep task) =>
            {
                task.Id = subSteps.Count + 1;
                subSteps.Add(task);

                return task;
            });

            mockRepo.Setup(r => r.UpdateAsync(It.IsAny<SubStep>())).Callback((SubStep task) =>
            {
                var newTasks = subSteps.Where((r) => r.Id != task.Id);
                subSteps = newTasks.ToList();

                subSteps.Add(task);
            });

            return mockRepo;
        }
    }
}

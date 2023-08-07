using Application.Contracts.Persistence;
using Domain.Entities;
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
                new Step()
                {
                    Id = 1,
                    StepName = "Register",
                    Description = "Register to the system",
                    Order = 1
                },
                new Step()
                {
                    Id = 2,
                    StepName = "Prerequisites",
                    Description = "Complete the prerequisites",
                    Order = 2
                },
                new Step()
                {
                    Id = 3,
                    StepName = "Application",
                    Description = "Apply to the program",
                    Order = 3
                },
                new Step()
                {
                    Id = 4,
                    StepName = "Waitlist",
                    Description = "Wait for the results",
                    Order = 4
                },
            };

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(steps);

            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long id) =>
                    {
                        return steps.FirstOrDefault((s) => s.Id == id);
                    }
                );

            mockRepo
                .Setup(r => r.GetByIdWithSubStepsAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        return steps.FirstOrDefault((r) => r.Id == Id);
                    }
                );

            mockRepo.Setup(r => r.GetAllStepsWithSubStepsAsync()).ReturnsAsync(steps);

            mockRepo
                .Setup(r => r.AddAsync(It.IsAny<Step>()))
                .ReturnsAsync(
                    (Step task) =>
                    {
                        task.Id = steps.Count + 1;
                        steps.Add(task);

                        return task;
                    }
                );

            mockRepo
                .Setup(r => r.UpdateAsync(It.IsAny<Step>()))
                .Callback(
                    (Step task) =>
                    {
                        var newTasks = steps.Where((r) => r.Id != task.Id);
                        steps = newTasks.ToList();
                        steps.Add(task);
                    }
                );

            mockRepo
                .Setup(r => r.DeleteAsync(It.IsAny<Step>()))
                .Callback(
                    (Step task) =>
                    {
                        steps.Remove(task);
                    }
                );

            mockRepo
                .Setup(r => r.Exists(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        return steps.FirstOrDefault((r) => r.Id == Id) != null;
                    }
                );

            mockRepo
                .Setup(r => r.IsOrderUnique(It.IsAny<int>()))
                .ReturnsAsync(
                    (int order) =>
                    {
                        return steps.FirstOrDefault((r) => r.Order == order) is null;
                    }
                );

            return mockRepo;
        }
    }
}

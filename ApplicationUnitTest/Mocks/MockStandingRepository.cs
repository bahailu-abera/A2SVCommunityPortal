using Application.Contracts.Persistence;

using Domain;

using Moq;

namespace ApplicationUnitTest.Mocks
{
    public static class MockStandingRepository
    {
        public static Mock<IStandingRepository> GetStandingRepository()
        {
            var standings = new List<Standing>
            {
                new Standing
                {
                    Id = 1,
                    Rank = 1,
                    QuestionsSolved = 1,
                    ContestId = 1,
                    UserId = "1"
                },
                new Standing
                {
                    Id = 2,
                    Rank = 2,
                    QuestionsSolved = 2,
                    ContestId = 2,
                    UserId = "2"
                }
            };

            var mockRepo = new Mock<IStandingRepository>();

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(standings);

            mockRepo
                .Setup(r => r.AddAsync(It.IsAny<Standing>()))
                .ReturnsAsync(
                    (Standing task) =>
                    {
                        task.Id = standings.Count() + 1;
                        standings.Add(task);
                        return task;
                    }
                );

            mockRepo
                .Setup(r => r.UpdateAsync(It.IsAny<Standing>()))
                .Callback(
                    (Standing task) =>
                    {
                        var newTasks = standings.Where((r) => r.Id != task.Id);
                        standings = newTasks.ToList();
                        standings.Add(task);
                    }
                );

            mockRepo
                .Setup(r => r.DeleteAsync(It.IsAny<Standing>()))
                .Callback(
                    (Standing task) =>
                    {
                        standings.Remove(task);
                    }
                );

            mockRepo
                .Setup(r => r.Exists(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        var Task = standings.FirstOrDefault((r) => r.Id == Id);
                        return Task != null;
                    }
                );
            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        var Task = standings.FirstOrDefault((r) => r.Id == Id);
                        return Task;
                    }
                );

            return mockRepo;
        }

        internal static object GetTaskRepository()
        {
            throw new NotImplementedException();
        }
    }
}

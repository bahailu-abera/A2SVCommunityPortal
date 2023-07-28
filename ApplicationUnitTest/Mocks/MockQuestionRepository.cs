using Application.Contracts.Persistence;

using Domain;

using Moq;

namespace ApplicationUnitTest.Mocks
{
    public class MockQuestionRepository
    {
        public static Mock<IQuestionRepository> GetQuestionRepository()
        {
            var Questions = new List<Question>
            {
                new Question
                {
                    Id = 1,
                    Name = "Name1",
                    ContestId = 1,
                },
                new Question
                {
                    Id = 2,
                    Name = "Name2",
                    ContestId = 2,
                }
            };

            var mockRepo = new Mock<IQuestionRepository>();

            mockRepo.Setup(r => r.GetAllPopulatedAsync()).ReturnsAsync(Questions);

            mockRepo
                .Setup(r => r.GetByIdPopulatedAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        var result = Questions.FirstOrDefault((r) => r.Id == Id);
                        return result!;
                    }
                );

            mockRepo
                .Setup(r => r.GetQuestionByNameAndContestId(It.IsAny<long>(), It.IsAny<string>()))
                .ReturnsAsync(
                    (long contestId, string name) =>
                    {
                        var question = Questions.FirstOrDefault(
                            q => q.Name.ToLower() == name.ToLower() && q.ContestId == contestId
                        );
                        return question!;
                    }
                );

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(Questions);

            mockRepo
                .Setup(r => r.AddAsync(It.IsAny<Question>()))
                .ReturnsAsync(
                    (Question task) =>
                    {
                        task.Id = Questions.Count() + 1;
                        Questions.Add(task);
                        return task;
                    }
                );

            mockRepo
                .Setup(r => r.UpdateAsync(It.IsAny<Question>()))
                .Callback(
                    (Question task) =>
                    {
                        var newTasks = Questions.Where((r) => r.Id != task.Id);
                        Questions = newTasks.ToList();
                        Questions.Add(task);
                    }
                );

            mockRepo
                .Setup(r => r.DeleteAsync(It.IsAny<Question>()))
                .Callback(
                    (Question task) =>
                    {
                        Questions.Remove(task);
                    }
                );

            mockRepo
                .Setup(r => r.Exists(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        var Task = Questions.FirstOrDefault((r) => r.Id == Id);
                        return Task != null;
                    }
                );
            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        var Task = Questions.FirstOrDefault((r) => r.Id == Id);
                        return Task;
                    }
                );
            return mockRepo;
        }
    }
}

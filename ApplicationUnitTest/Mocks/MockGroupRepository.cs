using Application.Contracts.Persistence;
using Domain.Entities;
using Moq;

namespace Application.UnitTest.Mocks
{
    public static class MockGroupRepository
    {
        public static Mock<IGroupRepository> GetTaskRepository()
        {
            var groups = new List<Group>
            {
                new Group
                {
                    Id = 1,
                    Name = "group 1",
                    Members = new List<UserProfile>()
                },
                new Group
                {
                    Id = 2,
                    Name = "Group 2",
                    Members = new List<UserProfile>()
                }
            };

            var mockRepo = new Mock<IGroupRepository>();

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(groups);

            mockRepo
                .Setup(r => r.AddAsync(It.IsAny<Group>()))
                .ReturnsAsync(
                    (Group task) =>
                    {
                        task.Id = groups.Count + 1;
                        groups.Add(task);
                        return task;
                    }
                );

            mockRepo
                .Setup(r => r.UpdateAsync(It.IsAny<Group>()))
                .Callback(
                    (Group task) =>
                    {
                        var newTasks = groups.Where((r) => r.Id != task.Id);
                        groups = newTasks.ToList();
                        groups.Add(task);
                    }
                );

            mockRepo
                .Setup(r => r.DeleteAsync(It.IsAny<Group>()))
                .Callback(
                    (Group task) =>
                    {
                        groups.Remove(task);
                    }
                );

            mockRepo
                .Setup(r => r.Exists(It.IsAny<long>()))
                .ReturnsAsync(
                    (long id) =>
                    {
                        var task = groups.FirstOrDefault((r) => r.Id == id);
                        return task != null;
                    }
                );

            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long id) =>
                    {
                        return groups.FirstOrDefault((r) => r.Id == id);
                    }
                );

            return mockRepo;
        }
    }
}

using Application.Contracts.Persistence;
using Domain.Entities;
using Moq;

namespace Application.UnitTest.Mocks
{
    public static class MockGroupRepository
    {
        public static Mock<IGroupRepository> GetTaskRepository()
        {
            var Groups = new List<Group>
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

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(Groups);

            mockRepo
                .Setup(r => r.AddAsync(It.IsAny<Group>()))
                .ReturnsAsync(
                    (Group task) =>
                    {
                        task.Id = Groups.Count + 1;
                        Groups.Add(task);
                        return task;
                    }
                );

            mockRepo
                .Setup(r => r.UpdateAsync(It.IsAny<Group>()))
                .Callback(
                    (Group task) =>
                    {
                        var newTasks = Groups.Where((r) => r.Id != task.Id);
                        Groups = newTasks.ToList();
                        Groups.Add(task);
                    }
                );

            mockRepo
                .Setup(r => r.DeleteAsync(It.IsAny<Group>()))
                .Callback(
                    (Group task) =>
                    {
                        Groups.Remove(task);
                    }
                );

            mockRepo
                .Setup(r => r.Exists(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        var Task = Groups.FirstOrDefault((r) => r.Id == Id);
                        return Task != null;
                    }
                );

            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        return Groups.FirstOrDefault((r) => r.Id == Id);
                    }
                );

            return mockRepo;
        }
    }
}

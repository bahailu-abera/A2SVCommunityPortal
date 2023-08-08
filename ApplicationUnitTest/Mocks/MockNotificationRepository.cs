using Application.Contracts.Persistence;
using Domain.Common;
using Domain.Entities;
using Moq;

namespace Application.UnitTest.Mocks
{
    public static class MockNotificationRepository
    {
        public static Mock<INotificationRepository> GetTaskRepository()
        {
            var notifications = new List<Notification>
            {
                new Notification
                {
                    Id = 1,
                    Title = "Test",
                    Content = "Hello world",
                    UserId = "UserId"
                },
                new Notification
                {
                    Id = 2,
                    Title = "Test2",
                    Content = "Hello world",
                    UserId = "userid"
                }
            };

            var mockRepo = new Mock<INotificationRepository>();

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(notifications);

            mockRepo
                .Setup(
                    r => r.GetAllNotifications(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())
                )
                .ReturnsAsync(
                    (string userId, int pageNumber, int pageSize) =>
                    {
                        var userNotifications = notifications
                            .Where(notification => notification.UserId == userId)
                            .OrderBy(notification => notification.IsRead ? 1 : 0)
                            .ThenBy(notification => notification.DateCreated)
                            .ToList();

                        int count = userNotifications.Count;

                        var page = userNotifications
                            .Skip((pageNumber - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

                        return new PaginatedList<Notification>(page, count);
                    }
                );

            mockRepo
                .Setup(r => r.AddAsync(It.IsAny<Notification>()))
                .ReturnsAsync(
                    (Notification task) =>
                    {
                        task.Id = notifications.Count + 1;
                        notifications.Add(task);
                        return task;
                    }
                );

            mockRepo
                .Setup(
                    r => r.GetAllNotifications(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())
                )
                .ReturnsAsync(
                    (string userId, int pageNumber, int pageSize) =>
                    {
                        var userNotifications = notifications
                            .Where(notification => notification.UserId == userId)
                            .OrderBy(notification => notification.IsRead ? 1 : 0)
                            .ThenBy(notification => notification.DateCreated)
                            .ToList();

                        int count = userNotifications.Count;

                        var page = userNotifications
                            .Skip((pageNumber - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

                        return new PaginatedList<Notification>(page, count);
                    }
                );

            mockRepo
                .Setup(r => r.UpdateAsync(It.IsAny<Notification>()))
                .Callback(
                    (Notification task) =>
                    {
                        var newTasks = notifications.Where((r) => r.Id != task.Id);
                        notifications = newTasks.ToList();
                        notifications.Add(task);
                    }
                );

            mockRepo
                .Setup(r => r.DeleteAsync(It.IsAny<Notification>()))
                .Callback(
                    (Notification task) =>
                    {
                        notifications.Remove(task);
                    }
                );

            mockRepo
                .Setup(r => r.Exists(It.IsAny<long>()))
                .ReturnsAsync(
                    (long id) =>
                    {
                        var task = notifications.FirstOrDefault((r) => r.Id == id);
                        return task != null;
                    }
                );

            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long id) =>
                    {
                        return notifications.FirstOrDefault((r) => r.Id == id);
                    }
                );

            return mockRepo;
        }
    }
}

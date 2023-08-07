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
            var Notifications = new List<Notification>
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

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(Notifications);

            mockRepo
                .Setup(
                    r => r.GetAllNotifications(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())
                )
                .ReturnsAsync(
                    (string userId, int pageNumber, int pageSize) =>
                    {
                        var userNotifications = Notifications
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
                        task.Id = Notifications.Count + 1;
                        Notifications.Add(task);
                        return task;
                    }
                );

            mockRepo
                .Setup(
                    r => r.GetAllNotifications(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())
                )
                .ReturnsAsync(
                    (string UserId, int PageNumber, int PageSize) =>
                    {
                        var userNotifications = Notifications
                            .Where(notification => notification.UserId == UserId)
                            .OrderBy(notification => notification.IsRead ? 1 : 0)
                            .ThenBy(notification => notification.DateCreated)
                            .ToList();

                        int count = userNotifications.Count;

                        var page = userNotifications
                            .Skip((PageNumber - 1) * PageSize)
                            .Take(PageSize)
                            .ToList();

                        return new PaginatedList<Notification>(page, count);
                    }
                );

            mockRepo
                .Setup(r => r.UpdateAsync(It.IsAny<Notification>()))
                .Callback(
                    (Notification task) =>
                    {
                        var newTasks = Notifications.Where((r) => r.Id != task.Id);
                        Notifications = newTasks.ToList();
                        Notifications.Add(task);
                    }
                );

            mockRepo
                .Setup(r => r.DeleteAsync(It.IsAny<Notification>()))
                .Callback(
                    (Notification task) =>
                    {
                        Notifications.Remove(task);
                    }
                );

            mockRepo
                .Setup(r => r.Exists(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        var Task = Notifications.FirstOrDefault((r) => r.Id == Id);
                        return Task != null;
                    }
                );

            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        return Notifications.FirstOrDefault((r) => r.Id == Id);
                    }
                );

            return mockRepo;
        }
    }
}

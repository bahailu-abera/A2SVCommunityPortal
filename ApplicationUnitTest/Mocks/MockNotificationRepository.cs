using System.Globalization;
using Application.Contracts.Persistence;
using Domain;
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
                    // NotifyTime = DateTime.ParseExact("20/02/2023 00:00", "dd/MM/yyyy hh:mm", CultureInfo.InvariantCulture),
                    Content = "Hello world"
                 },

                new Notification
                {
                    Id = 2,
                    // NotifyTime = DateTime.ParseExact("20/02/2023 00:00", "dd/MM/yyyy hh:mm", CultureInfo.InvariantCulture),
                    Content = "Hello world"
                 }
            };

            var mockRepo = new Mock<INotificationRepository>();

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(Notifications);

            mockRepo.Setup(r => r.AddAsync(It.IsAny<Notification>())).ReturnsAsync((Notification task) =>
            {
                task.Id = Notifications.Count() + 1;
                Notifications.Add(task);
                return task;
            });

            mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Notification>())).Callback((Notification task) =>
            {
                var newTasks = Notifications.Where((r) => r.Id != task.Id);
                Notifications = newTasks.ToList();
                Notifications.Add(task);
            });

            mockRepo.Setup(r => r.DeleteAsync(It.IsAny<Notification>())).Callback((Notification task) =>
            {
                Notifications.Remove(task);
            });

            mockRepo.Setup(r => r.Exists(It.IsAny<long>())).ReturnsAsync((long Id) =>
            {
                var Task = Notifications.FirstOrDefault((r) => r.Id == Id);
                return Task != null;
            });


            mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<long>())).ReturnsAsync((long Id) =>
            {
                return Notifications.FirstOrDefault((r) => r.Id == Id);
            });

            return mockRepo;

        }
    }
}

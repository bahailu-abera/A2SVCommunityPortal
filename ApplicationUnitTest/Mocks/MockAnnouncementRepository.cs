using Application.Contracts.Persistence;

using Domain;

using Moq;

namespace ApplicationUnitTest.Mocks
{
    public static class MockAnnouncementRepository
    {
        public static Mock<IAnnouncementRepository> GetAnnouncementRepository()
        {
            var mockRepo = new Mock<IAnnouncementRepository>();

            var announcements = new List<Announcement>
            {
                new Announcement
                {
                    Id = 1,
                    Title = "announcement one",
                    Description = "Description",
                },
                new Announcement
                {
                    Id = 2,
                    Title = "announcement two",
                    Description = "Description",
                },
                new Announcement
                {
                    Id = 3,
                    Title = "announcement three",
                    Description = "Description",
                }
            };

            mockRepo
                .Setup(b => b.AddAsync(It.IsAny<Announcement>()))
                .ReturnsAsync(
                    (Announcement announcement) =>
                    {
                        announcement.Id = announcements.Count + 1;
                        announcements.Add(announcement);

                        return announcement;
                    }
                );

            mockRepo
                .Setup(b => b.UpdateAsync(It.IsAny<Announcement>()))
                .Callback(
                    (Announcement announcement) =>
                    {
                        var newAnnouncements = announcements
                            .Where((b) => b.Id != announcement.Id)
                            .ToList();
                        newAnnouncements.Add(announcement);

                        announcements = newAnnouncements;
                    }
                );

            mockRepo
                .Setup(b => b.DeleteAsync(It.IsAny<Announcement>()))
                .Callback(
                    (Announcement announcement) =>
                    {
                        announcements.Remove(announcement);
                    }
                );

            mockRepo
                .Setup(b => b.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        return announcements.Find((b) => b.Id == Id);
                    }
                );

            mockRepo
                .Setup(b => b.GetAllAsync())
                .ReturnsAsync(() =>
                {
                    return announcements;
                });

            return mockRepo;
        }
    }
}

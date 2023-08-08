using Application.Contracts.Persistence;
using Domain.Entities;
using Moq;

namespace ApplicationUnitTest.Mocks
{
    public static class MockAnnouncementRepository
    {
        public static Mock<IAnnouncementRepository> GetAnnouncementRepository()
        {
            var mockRepo = new Mock<IAnnouncementRepository>();

            var blogs = new List<Announcement>
            {
                new Announcement
                {
                    Id = 1,
                    Title = "blog one",
                    Description = "Description",
                },

                new Announcement
                {
                    Id = 2,
                    Title = "blog two",
                    Description = "Description",
                },

                new Announcement
                {
                    Id = 3,
                    Title = "blog three",
                    Description = "Description",
                }
            };

            mockRepo.Setup(b => b.AddAsync(It.IsAny<Announcement>())).ReturnsAsync((Announcement blog) =>
            {

                blog.Id = blogs.Count + 1;
                blogs.Add(blog);

                return blog;
            });

            mockRepo.Setup(b => b.UpdateAsync(It.IsAny<Announcement>())).Callback((Announcement blog) =>
            {

                var newAnnouncements = blogs.Where((b) => b.Id != blog.Id).ToList();
                newAnnouncements.Add(blog);

                blogs = newAnnouncements;
            });

            mockRepo.Setup(b => b.DeleteAsync(It.IsAny<Announcement>())).Callback((Announcement blog) =>
            {
                blogs.Remove(blog);
            });

            mockRepo.Setup(b => b.GetByIdAsync(It.IsAny<long>())).ReturnsAsync((long id) =>
            {
                return blogs.Find((b) => b.Id == id);
            });

            mockRepo.Setup(b => b.GetAllAsync()).ReturnsAsync(() =>
            {
                return blogs;
            });

            return mockRepo;
        }
    }
}

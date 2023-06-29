using Application.Contracts.Persistence;
using Domain;
using Moq;

namespace ApplicationUnitTest.Mocks
{
    public class MockBlogRepository
    {
        public static Mock<IBlogRepository> GetBlogRepository()
        {
            var mockRepo = new Mock<IBlogRepository>();

            var blogs = new List<Blog>
            {
                new Blog
                {
                    Id = 1,
                    Title = "blog one",
                    Description = "Description",
                },

                new Blog
                {
                    Id = 2,
                    Title = "blog two",
                    Description = "Description",
                },

                new Blog
                {
                    Id = 3,
                    Title = "blog three",
                    Description = "Description",
                }
            };

            mockRepo.Setup(b => b.AddAsync(It.IsAny<Blog>())).ReturnsAsync((Blog blog) =>
            {

                blog.Id = blogs.Count + 1;
                blogs.Add(blog);

                return blog;
            });

            mockRepo.Setup(b => b.UpdateAsync(It.IsAny<Blog>())).Callback((Blog blog) =>
            {

                var newBlogs = blogs.Where((b) => b.Id != blog.Id).ToList();
                newBlogs.Add(blog);

                blogs = newBlogs;
            });

            mockRepo.Setup(b => b.DeleteAsync(It.IsAny<Blog>())).Callback((Blog blog) =>
            {
                blogs.Remove(blog);
            });

            mockRepo.Setup(b => b.GetByIdAsync(It.IsAny<long>())).ReturnsAsync((long Id) =>
            {
                return blogs.FirstOrDefault((b) => b.Id == Id);
            });

            mockRepo.Setup(b => b.GetAllAsync()).ReturnsAsync(() =>
            {
                return blogs;
            });

            return mockRepo;
        }
    }
}

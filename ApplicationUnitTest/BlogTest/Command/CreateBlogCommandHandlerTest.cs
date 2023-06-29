using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Blogs.Command;
using Application.Features.Blogs.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.BlogTest.Command
{
    public class CreateBlogCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly CreateBlogCommandHandler _handler;
        private readonly CreateBlogDto _blogDto;

        public CreateBlogCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new CreateBlogCommandHandler(_mockUnitOfWork.Object, _mapper);

            _blogDto = new CreateBlogDto
            {
                Title = "test title",
                Description = "test description",
            };
        }

        [Fact]
        public async Task CreateValidBlog()
        {
            var blogs = await _mockUnitOfWork.Object.BlogRepo.GetAllAsync();
            var blogsCount = blogs.Count();

            var result = await _handler.Handle(new CreateBlogCommand() { Blog = _blogDto }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<long>>();

            blogs = await _mockUnitOfWork.Object.BlogRepo.GetAllAsync();

            blogs.Count().ShouldBe(blogsCount + 1);

        }

        [Fact]
        public async Task CreateInValidBlog()
        {
            var blogs = await _mockUnitOfWork.Object.BlogRepo.GetAllAsync();
            var blogsCount = blogs.Count();
            _blogDto.Title = null;

            var result = await _handler.Handle(new CreateBlogCommand() { Blog = _blogDto }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<long>>();

            blogs = await _mockUnitOfWork.Object.BlogRepo.GetAllAsync();

            blogs.Count().ShouldBe(blogsCount);
        }

        [Fact]
        public async Task CreateNotificationForAllUsers()
        {
            var notifications = await _mockUnitOfWork.Object.NotificationRepo.GetAllAsync();
            var users = _mockUnitOfWork.Object.UserManager.Users;

            var notificationCount = notifications.Count();
            var usersCount = users.Count();

            var result = await _handler.Handle(new CreateBlogCommand() { Blog = _blogDto }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<long>>();

            notifications = await _mockUnitOfWork.Object.NotificationRepo.GetAllAsync();

            notifications.Count().ShouldBe(notificationCount + usersCount);
        }
    }
}

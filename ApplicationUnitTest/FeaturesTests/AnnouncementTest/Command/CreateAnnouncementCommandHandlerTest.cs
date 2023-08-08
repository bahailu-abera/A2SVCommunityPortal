using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Announcements.Commands;
using Application.Features.Announcements.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.AnnouncementTest.Command
{
    public class CreateAnnouncementCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly CreateAnnouncementCommandHandler _handler;
        private readonly CreateAnnouncementDto _blogDto;

        public CreateAnnouncementCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new CreateAnnouncementCommandHandler(_mockUnitOfWork.Object, _mapper);

            _blogDto = new CreateAnnouncementDto
            {
                Title = "test title",
                Description = "test description",
            };
        }

        [Fact]
        public async Task CreateValidAnnouncement()
        {
            var blogs = await _mockUnitOfWork.Object.AnnouncementRepository.GetAllAsync();
            int blogsCount = blogs.Count();

            var result = await _handler.Handle(
                new CreateAnnouncementCommand() { Announcement = _blogDto },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<long>>();

            blogs = await _mockUnitOfWork.Object.AnnouncementRepository.GetAllAsync();

            blogs.Count().ShouldBe(blogsCount + 1);
        }

        [Fact]
        public async Task CreateInValidAnnouncement()
        {
            var blogs = await _mockUnitOfWork.Object.AnnouncementRepository.GetAllAsync();
            int blogsCount = blogs.Count();
            _blogDto.Title = null;

            var result = await _handler.Handle(
                new CreateAnnouncementCommand() { Announcement = _blogDto },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<long>>();

            blogs = await _mockUnitOfWork.Object.AnnouncementRepository.GetAllAsync();

            blogs.Count().ShouldBe(blogsCount);
        }

        [Fact]
        public async Task CreateNotificationForAllUsers()
        {
            var notifications = await _mockUnitOfWork.Object.NotificationRepository.GetAllAsync();
            var users = _mockUnitOfWork.Object.UserManager.Users;

            int notificationCount = notifications.Count();
            int usersCount = users.Count();

            var result = await _handler.Handle(
                new CreateAnnouncementCommand() { Announcement = _blogDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();

            notifications = await _mockUnitOfWork.Object.NotificationRepository.GetAllAsync();

            notifications.Count().ShouldBe(notificationCount + usersCount);
        }
    }
}

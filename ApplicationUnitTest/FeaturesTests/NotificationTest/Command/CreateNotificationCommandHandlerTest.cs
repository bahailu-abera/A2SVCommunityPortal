using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notifications.Commands;
using Application.Features.Notifications.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.NotificationTest.Command
{
    public class CreateNotificationCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;

        private readonly CreateNotificationDto _notificationDto;
        private readonly CreateNotificationCommandHandler _handler;

        public CreateNotificationCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _notificationDto = new CreateNotificationDto
            {
                Content = "Hello world",
                Title = "TestTitle",
                UserId = "UserId3"
            };

            _handler = new CreateNotificationCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task CreateNotification()
        {
            var result = await _handler.Handle(
                new CreateNotificationCommand() { Notification = _notificationDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();

            var notifications = await _mockUnitOfWork.Object.NotificationRepository.GetAllAsync();
            notifications.Count().ShouldBe(3);
        }

        [Fact]
        public async Task InvalidNotificationAdded()
        {
            _notificationDto.Content = null;
            await _handler.Handle(
                new CreateNotificationCommand() { Notification = _notificationDto },
                CancellationToken.None
            );

            var tasks = await _mockUnitOfWork.Object.NotificationRepository.GetAllAsync();

            tasks.Count().ShouldBe(2);
        }
    }
}

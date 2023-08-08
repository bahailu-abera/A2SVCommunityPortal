using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notifications.Commands;
using Application.Features.Notifications.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.NotificationTest.Command
{
    public class UpdateNotificationCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly UpdateNotificationDto _notificationDto;
        private readonly UpdateNotificationCommandHandler _handler;

        public UpdateNotificationCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _notificationDto = new UpdateNotificationDto { Id = 1, Content = "Hello mars" };

            _handler = new UpdateNotificationCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task UpdateNotification()
        {
            var result = await _handler.Handle(
                new UpdateNotificationCommand() { Notification = _notificationDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();
        }
    }
}

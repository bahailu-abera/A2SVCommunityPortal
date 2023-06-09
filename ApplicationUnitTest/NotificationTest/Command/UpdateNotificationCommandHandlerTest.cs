using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notifications.Command;
using Application.Features.Notifications.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using MediatR;
using Moq;
using Shouldly;
using System.Globalization;

namespace ApplicationUnitTest.Notificationtest.Command
{
    public class UpdateNotificationCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly UpdateNotificationDto _NotificationDto;
        private readonly UpdateNotificationCommandHandler _handler;
        public UpdateNotificationCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _NotificationDto = new UpdateNotificationDto
            {
                Id = 1,
                NotifyTime = DateTime.ParseExact("20/02/2024 00:00", "dd/MM/yyyy hh:mm", CultureInfo.InvariantCulture),
                Content = "Hello mars"
            };

            _handler = new UpdateNotificationCommandHandler(_mockUnitOfWork.Object, _mapper);

        }


        [Fact]
        public async Task UpdateNotification()
        {
            var result = await _handler.Handle(new UpdateNotificationCommand() { Notification = _NotificationDto }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var Task = await _mockUnitOfWork.Object.NotificationRepo.GetByIdAsync(_NotificationDto.Id);
        }

        [Fact]
        public async Task Update_With_Invalid_TaskNO()
        {
            _NotificationDto.Id = -1;
            await _handler.Handle(new UpdateNotificationCommand() { Notification = _NotificationDto }, CancellationToken.None);


        }


    }
}




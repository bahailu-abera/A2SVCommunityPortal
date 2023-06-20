using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notifications.Command;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using MediatR;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.NotificationTest.Command
{
    public class DeleteNotificationCommandHandlerTest
    {

        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id { get; set; }
        private readonly DeleteNotificationCommandHandler _handler;
        public DeleteNotificationCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 2;

            _handler = new DeleteNotificationCommandHandler(_mockRepo.Object, _mapper);

        }


        [Fact]
        public async Task DeleteNotification()
        {

            var result = await _handler.Handle(new DeleteNotificationCommand() { Id = _id }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var Notifications = await _mockRepo.Object.NotificationRepo.GetAllAsync();

            Notifications.Count().ShouldBe(1);
        }

        [Fact]
        public async Task Delete_Notification_Doesnt_Exist()
        {

            _id = 0;
            var result = await _handler.Handle(new DeleteNotificationCommand() { Id = _id }, CancellationToken.None);
            result.ShouldBe(null);

            var Notifications = await _mockRepo.Object.NotificationRepo.GetAllAsync();
            Notifications.Count().ShouldBe(2);

        }
    }
}




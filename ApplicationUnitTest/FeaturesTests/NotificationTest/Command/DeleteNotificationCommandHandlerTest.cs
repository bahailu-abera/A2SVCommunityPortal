using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notifications.Command;
using Application.UnitTest.Mocks;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.NotificationTest.Command
{
    public class DeleteNotificationCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id { get; set; }
        private readonly DeleteNotificationCommandHandler _handler;

        public DeleteNotificationCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();

            _id = 2;

            _handler = new DeleteNotificationCommandHandler(_mockRepo.Object);
        }

        [Fact]
        public async Task DeleteNotification()
        {
            var result = await _handler.Handle(
                new DeleteNotificationCommand() { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var Notifications = await _mockRepo.Object.NotificationRepository.GetAllAsync();

            Notifications.Count().ShouldBe(1);
        }

        [Fact]
        public async Task DeleteNotificationDoesntExist()
        {
            _id = 0;
            var result = await _handler.Handle(
                new DeleteNotificationCommand() { Id = _id },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var Notifications = await _mockRepo.Object.NotificationRepository.GetAllAsync();
            Notifications.Count().ShouldBe(2);
        }
    }
}

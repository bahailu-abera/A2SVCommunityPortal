using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notifications.Commands;
using Application.UnitTest.Mocks;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.NotificationTest.Command
{
    public class DeleteNotificationCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long Id { get; set; }
        private readonly DeleteNotificationCommandHandler _handler;

        public DeleteNotificationCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();

            Id = 2;

            _handler = new DeleteNotificationCommandHandler(_mockRepo.Object);
        }

        [Fact]
        public async Task DeleteNotification()
        {
            var result = await _handler.Handle(
                new DeleteNotificationCommand() { Id = Id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var notifications = await _mockRepo.Object.NotificationRepository.GetAllAsync();

            notifications.Count().ShouldBe(1);
        }

        [Fact]
        public async Task DeleteNotificationDoesntExist()
        {
            Id = 0;
            var result = await _handler.Handle(
                new DeleteNotificationCommand() { Id = Id },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var notifications = await _mockRepo.Object.NotificationRepository.GetAllAsync();
            notifications.Count().ShouldBe(2);
        }
    }
}

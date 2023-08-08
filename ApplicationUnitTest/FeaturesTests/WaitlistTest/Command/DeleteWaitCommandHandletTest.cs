using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Waitlists.Commands;
using Application.UnitTest.Mocks;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.WaitlistTest.Command
{
    public class DeleteWaitlistCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long Id { get; set; }
        private readonly DeleteWaitlistCommandHandler _handler;

        public DeleteWaitlistCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();

            Id = 2;

            _handler = new DeleteWaitlistCommandHandler(_mockRepo.Object);
        }

        [Fact]
        public async Task DeleteWaitlist()
        {
            var result = await _handler.Handle(
                new DeleteWaitlistCommand() { Id = Id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var waitlists = await _mockRepo.Object.WaitlistRepository.GetAllAsync();

            waitlists.Count().ShouldBe(1);
        }

        [Fact]
        public async Task Delete_Waitlist_Doesnt_Exist()
        {
            Id = 0;
            var result = await _handler.Handle(
                new DeleteWaitlistCommand() { Id = Id },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var waitlists = await _mockRepo.Object.WaitlistRepository.GetAllAsync();
            waitlists.Count().ShouldBe(2);
        }
    }
}

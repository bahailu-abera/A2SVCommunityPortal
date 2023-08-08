using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Commands;
using Application.UnitTest.Mocks;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.ContestTest.Command
{
    public class DeleteContestCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockRepo;

        private readonly DeleteContestCommandHandler _handler;

        public DeleteContestCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            Id = 2;

            _handler = new DeleteContestCommandHandler(_mockRepo.Object);
        }

        private long Id { get; set; }

        [Fact]
        public async Task DeleteContest()
        {
            var result = await _handler.Handle(
                new DeleteContestCommand() { Id = Id },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<Unit>>();

            var contests = await _mockRepo.Object.ContestsRepository.GetAllAsync();

            contests.Count().ShouldBe(1);
        }

        [Fact]
        public async Task DeleteContestDoesntExist()
        {
            Id = 0;
            var result = await _handler.Handle(
                new DeleteContestCommand() { Id = Id },
                CancellationToken.None
            );

            result.ShouldBe(null);

            var contests = await _mockRepo.Object.ContestsRepository.GetAllAsync();
            contests.Count().ShouldBe(2);
        }
    }
}

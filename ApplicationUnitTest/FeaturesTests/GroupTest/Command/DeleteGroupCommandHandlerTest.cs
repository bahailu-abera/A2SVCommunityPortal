using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Commands;
using Application.UnitTest.Mocks;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.GroupTest.Command
{
    public class DeleteGroupCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long Id { get; set; }
        private readonly DeleteGroupCommandHandler _handler;

        public DeleteGroupCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();

            Id = 2;

            _handler = new DeleteGroupCommandHandler(_mockRepo.Object);
        }

        [Fact]
        public async Task DeleteGroup()
        {
            var result = await _handler.Handle(
                new DeleteGroupCommand() { Id = Id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var groups = await _mockRepo.Object.GroupRepository.GetAllAsync();

            groups.Count().ShouldBe(1);
        }

        [Fact]
        public async Task DeleteGroupDoesntExist()
        {
            Id = 0;
            var result = await _handler.Handle(
                new DeleteGroupCommand() { Id = Id },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var groups = await _mockRepo.Object.GroupRepository.GetAllAsync();
            groups.Count().ShouldBe(2);
        }
    }
}

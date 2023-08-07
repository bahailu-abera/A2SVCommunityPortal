using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Command;
using Application.UnitTest.Mocks;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.GroupTest.Command
{
    public class DeleteGroupCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id { get; set; }
        private readonly DeleteGroupCommandHandler _handler;

        public DeleteGroupCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();

            _id = 2;

            _handler = new DeleteGroupCommandHandler(_mockRepo.Object);
        }

        [Fact]
        public async Task DeleteGroup()
        {
            var result = await _handler.Handle(
                new DeleteGroupCommand() { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var Groups = await _mockRepo.Object.GroupRepository.GetAllAsync();

            Groups.Count().ShouldBe(1);
        }

        [Fact]
        public async Task DeleteGroupDoesntExist()
        {
            _id = 0;
            var result = await _handler.Handle(
                new DeleteGroupCommand() { Id = _id },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var Groups = await _mockRepo.Object.GroupRepository.GetAllAsync();
            Groups.Count().ShouldBe(2);
        }
    }
}

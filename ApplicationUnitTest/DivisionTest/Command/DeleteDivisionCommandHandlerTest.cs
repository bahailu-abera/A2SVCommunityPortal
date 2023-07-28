using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Divisions.Command;
using Application.UnitTest.Mocks;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.DivisionTest.Command
{
    public class DeleteDivisionCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id { get; set; }
        private readonly DeleteDivisionCommandHandler _handler;

        public DeleteDivisionCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();

            _id = 2;

            _handler = new DeleteDivisionCommandHandler(_mockRepo.Object);
        }

        [Fact]
        public async Task DeleteDivision()
        {
            var result = await _handler.Handle(
                new DeleteDivisionCommand() { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var divisions = await _mockRepo.Object.DivisionsRepository.GetAllAsync();

            divisions.Count().ShouldBe(1);
        }

        [Fact]
        public async Task DeleteApplicationDoesntExist()
        {
            _id = 0;
            var result = await _handler.Handle(
                new DeleteDivisionCommand() { Id = _id },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var divisions = await _mockRepo.Object.DivisionsRepository.GetAllAsync();
            divisions.Count().ShouldBe(2);
        }
    }
}

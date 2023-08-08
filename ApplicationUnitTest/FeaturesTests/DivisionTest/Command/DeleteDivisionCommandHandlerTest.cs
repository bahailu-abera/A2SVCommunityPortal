using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Divisions.Commands;
using Application.UnitTest.Mocks;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.DivisionTest.Command
{
    public class DeleteDivisionCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long Id { get; set; }
        private readonly DeleteDivisionCommandHandler _handler;

        public DeleteDivisionCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();

            Id = 2;

            _handler = new DeleteDivisionCommandHandler(_mockRepo.Object);
        }

        [Fact]
        public async Task DeleteDivision()
        {
            var result = await _handler.Handle(
                new DeleteDivisionCommand() { Id = Id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var divisions = await _mockRepo.Object.DivisionsRepository.GetAllAsync();

            divisions.Count().ShouldBe(1);
        }

        [Fact]
        public async Task DeleteApplicationDoesntExist()
        {
            Id = 0;
            var result = await _handler.Handle(
                new DeleteDivisionCommand() { Id = Id },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var divisions = await _mockRepo.Object.DivisionsRepository.GetAllAsync();
            divisions.Count().ShouldBe(2);
        }
    }
}

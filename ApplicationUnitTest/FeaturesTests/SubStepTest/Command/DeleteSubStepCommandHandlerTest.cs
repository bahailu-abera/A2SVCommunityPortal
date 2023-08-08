using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.SubSteps.Commands;
using Application.UnitTest.Mocks;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.SubStepTest.Command
{
    public class DeleteSubStepCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly DeleteSubStepCommandHandler _handler;

        public DeleteSubStepCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            _handler = new DeleteSubStepCommandHandler(_mockUnitOfWork.Object);
        }

        [Fact]
        public async Task DeleteExistingSubStep()
        {
            var subSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            int subStepsCount = subSteps.Count();

            var result = await _handler.Handle(
                new DeleteSubStepCommand() { Id = 1 },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            subSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            subSteps.Count().ShouldBe(subStepsCount - 1);
        }

        [Fact]
        public async Task DeleteNonExisitingSubStep()
        {
            var subSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            int subStepsCount = subSteps.Count();

            var result = await _handler.Handle(
                new DeleteSubStepCommand() { Id = -1 },
                CancellationToken.None
            );

            result.ShouldBe(null);

            subSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();

            subSteps.Count().ShouldBe(subStepsCount);
        }
    }
}

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.SubSteps.Command;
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
            var SubSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            int SubStepsCount = SubSteps.Count();

            var result = await _handler.Handle(
                new DeleteSubStepCommand() { Id = 1 },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            SubSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            SubSteps.Count().ShouldBe(SubStepsCount - 1);
        }

        [Fact]
        public async Task DeleteNonExisitingSubStep()
        {
            var SubSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            int SubStepsCount = SubSteps.Count();

            var result = await _handler.Handle(
                new DeleteSubStepCommand() { Id = -1 },
                CancellationToken.None
            );

            result.ShouldBe(null);

            SubSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();

            SubSteps.Count().ShouldBe(SubStepsCount);
        }
    }
}

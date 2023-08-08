using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Steps.Commands;
using Application.UnitTest.Mocks;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.StepTest.Command
{
    public class DeleteStepCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly DeleteStepCommandHandler _handler;

        public DeleteStepCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            _handler = new DeleteStepCommandHandler(_mockUnitOfWork.Object);
        }

        [Fact]
        public async Task DeleteExistingStep()
        {
            var steps = await _mockUnitOfWork.Object.StepRepository.GetAllAsync();
            int stepsCount = steps.Count();

            var result = await _handler.Handle(
                new DeleteStepCommand() { Id = 1 },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            steps = await _mockUnitOfWork.Object.StepRepository.GetAllAsync();
            steps.Count().ShouldBe(stepsCount - 1);
        }

        [Fact]
        public async Task DeleteNonExisitingStep()
        {
            var steps = await _mockUnitOfWork.Object.StepRepository.GetAllAsync();
            int stepsCount = steps.Count();

            var result = await _handler.Handle(
                new DeleteStepCommand() { Id = -1 },
                CancellationToken.None
            );

            result.ShouldBe(null);

            steps = await _mockUnitOfWork.Object.StepRepository.GetAllAsync();

            steps.Count().ShouldBe(stepsCount);
        }
    }
}

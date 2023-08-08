using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Steps.Commands;
using Application.Features.Steps.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.StepTest.Command
{
    public class UpdateStepCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly UpdateStepCommandHandler _handler;

        public UpdateStepCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _handler = new UpdateStepCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task UpdateExistingStep()
        {
            var step = await _mockUnitOfWork.Object.StepRepository.GetByIdAsync(1);

            step.StepName = "updated name";

            var stepDto = _mapper.Map<UpdateStepDto>(step);

            var result = await _handler.Handle(
                new UpdateStepCommand() { Step = stepDto },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<Unit>>();

            var updatedStep = await _mockUnitOfWork.Object.StepRepository.GetByIdAsync(1);

            updatedStep.StepName.ShouldBe("updated name");
        }

        [Fact]
        public async Task UpdateNoneExistingStep()
        {
            var stepDto = new UpdateStepDto
            {
                Id = -1,
                StepName = "test name",
                Description = "test description",
                Order = 12,
                IsCompleted = false
            };

            var result = await _handler.Handle(
                new UpdateStepCommand() { Step = stepDto },
                CancellationToken.None
            );

            result.ShouldBe(null);
        }
    }
}

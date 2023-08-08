using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Steps.Commands;
using Application.Features.Steps.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.StepTest.Command
{
    public class CreateStepCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly CreateStepDto _stepDto;
        private readonly CreateStepCommandHandler _handler;

        public CreateStepCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _stepDto = new CreateStepDto
            {
                StepName = "step name",
                Description = "step description",
                Order = 3
            };

            _handler = new CreateStepCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task CreateValidStep()
        {
            var steps = await _mockUnitOfWork.Object.StepRepository.GetAllAsync();
            int stepsCount = steps.Count();

            _stepDto.Order = stepsCount + 1;
            var result = await _handler.Handle(
                new CreateStepCommand() { Step = _stepDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();

            steps = await _mockUnitOfWork.Object.StepRepository.GetAllAsync();
            steps.Count().ShouldBe(stepsCount + 1);
        }

        [Fact]
        public async Task CreateInvalidStep()
        {
            _stepDto.StepName = null;

            var steps = await _mockUnitOfWork.Object.StepRepository.GetAllAsync();
            int stepsCount = steps.Count();

            await _handler.Handle(
                new CreateStepCommand() { Step = _stepDto },
                CancellationToken.None
            );

            steps = await _mockUnitOfWork.Object.StepRepository.GetAllAsync();
            steps.Count().ShouldBe(stepsCount);
        }
    }
}

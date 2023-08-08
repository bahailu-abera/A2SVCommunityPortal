using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.SubSteps.Commands;
using Application.Features.SubSteps.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.SubStepTest.Command
{
    public class CreateSubStepCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly CreateSubStepDto _subStepDto;
        private readonly CreateSubStepCommandHandler _handler;

        public CreateSubStepCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _subStepDto = new CreateSubStepDto
            {
                SubStepName = "SubStep name",
                Description = "SubStep description",
                MainStepId = 1,
                ConstraintSpecification = "true",
                Order = 12,
            };

            _handler = new CreateSubStepCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task CreateValidSubStep()
        {
            var subSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            int subStepsCount = subSteps.Count();

            _subStepDto.Order = subStepsCount + 1;
            var result = await _handler.Handle(
                new CreateSubStepCommand() { SubStep = _subStepDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();

            subSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            subSteps.Count().ShouldBe(subStepsCount + 1);
        }

        [Fact]
        public async Task CreateInvalidSubStep()
        {
            _subStepDto.SubStepName = null;

            var subSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            int subStepsCount = subSteps.Count();

            await _handler.Handle(
                new CreateSubStepCommand() { SubStep = _subStepDto },
                CancellationToken.None
            );

            subSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            subSteps.Count().ShouldBe(subStepsCount);
        }
    }
}

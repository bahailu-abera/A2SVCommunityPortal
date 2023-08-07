using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.SubSteps.Command;
using Application.Features.SubSteps.Dto;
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
            var SubSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            int SubStepsCount = SubSteps.Count();

            _subStepDto.Order = SubStepsCount + 1;
            var result = await _handler.Handle(
                new CreateSubStepCommand() { SubStep = _subStepDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();

            SubSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            SubSteps.Count().ShouldBe(SubStepsCount + 1);
        }

        [Fact]
        public async Task CreateInvalidSubStep()
        {
            _subStepDto.SubStepName = null;

            var SubSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            int SubStepsCount = SubSteps.Count();

            await _handler.Handle(
                new CreateSubStepCommand() { SubStep = _subStepDto },
                CancellationToken.None
            );

            SubSteps = await _mockUnitOfWork.Object.SubStepRepository.GetAllAsync();
            SubSteps.Count().ShouldBe(SubStepsCount);
        }
    }
}

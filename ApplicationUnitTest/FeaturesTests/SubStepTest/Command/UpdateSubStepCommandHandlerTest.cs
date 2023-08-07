using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.SubSteps.Command;
using Application.Features.SubSteps.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.SubStepTest.Command
{
    public class UpdateSubStepCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly UpdateSubStepCommandHandler _handler;

        public UpdateSubStepCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _handler = new UpdateSubStepCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task UpdateExistingSubStep()
        {
            var SubStep = await _mockUnitOfWork.Object.SubStepRepository.GetByIdAsync(1);

            SubStep.SubStepName = "updated name";

            var SubStepDto = _mapper.Map<UpdateSubStepDto>(SubStep);

            var result = await _handler.Handle(
                new UpdateSubStepCommand() { SubStep = SubStepDto },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<Unit>>();

            var updatedSubStep = await _mockUnitOfWork.Object.SubStepRepository.GetByIdAsync(1);

            updatedSubStep.SubStepName.ShouldBe("updated name");
        }

        [Fact]
        public async Task UpdateNoneExistingSubStep()
        {
            var SubStepDto = new UpdateSubStepDto
            {
                Id = -1,
                SubStepName = "test name",
                Description = "test description",
                MainStepId = 1,
                ConstraintSpecification = "true",
                Order = 12,
            };

            var result = await _handler.Handle(
                new UpdateSubStepCommand() { SubStep = SubStepDto },
                CancellationToken.None
            );

            result.ShouldBe(null);
        }
    }
}

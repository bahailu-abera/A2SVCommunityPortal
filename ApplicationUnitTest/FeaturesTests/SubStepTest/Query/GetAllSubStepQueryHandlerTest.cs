using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.SubSteps.Dtos;
using Application.Features.SubSteps.Queries;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.SubStepTest.Query
{
    public class GetAllSubStepQueryHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly GetAllSubStepQueryHandler _handler;

        public GetAllSubStepQueryHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new GetAllSubStepQueryHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task GetAllSubStep()
        {
            var result = await _handler.Handle(new GetAllSubStepQuery(), CancellationToken.None);

            result.ShouldBeOfType<CommonResponse<List<SubStepDto>>>();
        }
    }
}

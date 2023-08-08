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
    public class GetSubStepByIdQueryHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly GetSubStepByIdQueryHandler _handler;

        public GetSubStepByIdQueryHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new GetSubStepByIdQueryHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task GetSubStepById()
        {
            var result = await _handler.Handle(
                new GetSubStepByIdQuery() { Id = 1 },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<SubStepDto>>();
        }

        [Fact]
        public async Task GetNoneExistingSubStepById()
        {
            var result = await _handler.Handle(
                new GetSubStepByIdQuery() { Id = -1 },
                CancellationToken.None
            );

            result.ShouldBe(null);
        }
    }
}

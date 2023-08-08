using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Steps.Dtos;
using Application.Features.Steps.Queries;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.StepTest.Query
{
    public class GetStepByIdQueryHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly GetStepByIdQueryHandler _handler;

        public GetStepByIdQueryHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new GetStepByIdQueryHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task GetStepById()
        {
            var result = await _handler.Handle(
                new GetStepByIdQuery() { Id = 1 },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<StepDto>>();
        }

        [Fact]
        public async Task GetNoneExistingStepById()
        {
            var result = await _handler.Handle(
                new GetStepByIdQuery() { Id = -1 },
                CancellationToken.None
            );

            result.ShouldBe(null);
        }
    }
}

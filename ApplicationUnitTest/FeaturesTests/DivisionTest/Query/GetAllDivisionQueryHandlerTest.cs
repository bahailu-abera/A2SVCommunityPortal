using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Divisions.Dtos;
using Application.Features.Divisions.Queries;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.DivisionTest.Query
{
    public class GetAllDivisionQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private readonly GetAllDivisionQueryHandler _handler;

        public GetAllDivisionQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _handler = new GetAllDivisionQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetAllDivision()
        {
            var result = await _handler.Handle(new GetAllDivisionQuery(), CancellationToken.None);

            result.ShouldBeOfType<CommonResponse<List<DivisionDto>>>();
            result.Value.Count.ShouldBe(2);
        }
    }
}

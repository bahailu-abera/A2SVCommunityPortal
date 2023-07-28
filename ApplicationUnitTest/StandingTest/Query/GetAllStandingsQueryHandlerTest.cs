using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Standings.Dto;
using Application.Features.Standings.Query;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.StandingTest.Query
{
    public class GetAllStandingsQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private readonly GetAllStandingsQueryHandler _handler;

        public GetAllStandingsQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _handler = new GetAllStandingsQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetAllStandings()
        {
            var result = await _handler.Handle(new GetAllStandingsQuery(), CancellationToken.None);

            result.ShouldBeOfType<CommonResponse<List<StandingDto>>>();
            result.Value.Count().ShouldBe(2);
        }
    }
}

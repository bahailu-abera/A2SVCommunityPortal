using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dto;
using Application.Features.Contests.Query;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.ContestTest.Query
{
    public class GetAllContestQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private readonly GetAllContestQueryHandler _handler;

        public GetAllContestQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _handler = new GetAllContestQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetAllContest()
        {
            var result = await _handler.Handle(new GetAllContestQuery(), CancellationToken.None);

            result.ShouldBeOfType<CommonResponse<List<ContestDto>>>();

            result.Value.Count.ShouldBe(2);
        }
    }
}

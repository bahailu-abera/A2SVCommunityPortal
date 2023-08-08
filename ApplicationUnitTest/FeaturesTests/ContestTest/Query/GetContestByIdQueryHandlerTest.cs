using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dtos;
using Application.Features.Contests.Queries;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.ContestTest.Query
{
    public class GetContestByIdQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private readonly GetContestByIdQueryHandler _handler;
        private long _id;

        public GetContestByIdQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 1;
            _handler = new GetContestByIdQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetContestById()
        {
            var result = await _handler.Handle(
                new GetContestByIdQuery { Id = _id },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<ContestDetailDto>>();
            result.Value.Id.ShouldBe(_id);
        }

        [Fact]
        public async Task GetNonExistingContest()
        {
            _id = 0;
            var result = await _handler.Handle(
                new GetContestByIdQuery { Id = _id },
                CancellationToken.None
            );

            result.ShouldBeNull();
        }
    }
}

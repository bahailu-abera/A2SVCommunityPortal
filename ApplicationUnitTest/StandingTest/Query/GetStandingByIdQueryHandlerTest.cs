
using AutoMapper;
using Moq;
using Shouldly;
using Moq;
using Application.Contracts.Persistence;
using Application.Features.Standings.Query;
using Application.UnitTest.Mocks;
using Application.Profiles;
using Application.Features.Contests.Query;
using Application.Common;
using Application.Features.Standings.Dto;

namespace ApplicationUnitTest.StandingTest.Query
{
    public class GetStandingByIdQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id;
        private readonly GetStandingByIdQueryHandler _handler;

        public GetStandingByIdQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 1;
            _handler = new GetStandingByIdQueryHandler(_mockRepo.Object, _mapper);

        }

        [Fact]

        public async Task GetStandingById()
        {
            var result = await _handler.Handle(new GetStandingByIdQuery { Id = _id }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<StandingDto>>();
            result.Value.Id.ShouldBe(_id);
        }

        [Fact]

        public async Task GetNonExistingStanding()
        {
            _id = 0;
            var result = await _handler.Handle(new GetStandingByIdQuery { Id = _id }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<StandingDto>>();

            result.Value.ShouldBeNull();

        }
    }
}
using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntities.Dtos;
using Application.Features.ApplicationEntities.Queries;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.ApplicationTest.Query
{
    public class GetAllApplicationQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private readonly GetAllApplicationQueryHandler _handler;

        public GetAllApplicationQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _handler = new GetAllApplicationQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetAllApplication()
        {
            var result = await _handler.Handle(
                new GetAllApplicationQuery(),
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<List<ApplicationDto>>>();
            result.Value.Count.ShouldBe(2);
        }
    }
}

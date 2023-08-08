using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Dtos;
using Application.Features.Groups.Queries;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.GroupTest.Query
{
    public class GetAllGroupQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private readonly GetAllGroupQueryHandler _handler;

        public GetAllGroupQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _handler = new GetAllGroupQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetAllGroup()
        {
            var result = await _handler.Handle(new GetAllGroupQuery(), CancellationToken.None);

            result.ShouldBeOfType<CommonResponse<List<GroupDto>>>();
            result.Value.Count.ShouldBe(2);
        }
    }
}

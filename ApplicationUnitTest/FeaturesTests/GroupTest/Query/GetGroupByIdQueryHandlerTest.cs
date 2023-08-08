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
    public class GetGroupByIdQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id;
        private readonly GetGroupByIdQueryHandler _handler;

        public GetGroupByIdQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 1;
            _handler = new GetGroupByIdQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetGroupById()
        {
            var result = await _handler.Handle(
                new GetGroupByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<GroupDto>>();
            result.Value.Id.ShouldBe(_id);
        }

        [Fact]
        public async Task GetNonExistingGroup()
        {
            _id = 0;
            var result = await _handler.Handle(
                new GetGroupByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<GroupDto>>();

            result.Value.ShouldBeNull();
        }
    }
}

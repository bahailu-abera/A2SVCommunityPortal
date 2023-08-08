using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Waitlists.Dtos;
using Application.Features.Waitlists.Queries;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.WaitlistTest.Query
{
    public class GetWaitlistByIdQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id;
        private readonly GetWaitlistByIdQueryHandler _handler;

        public GetWaitlistByIdQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 1;
            _handler = new GetWaitlistByIdQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetWaitlistById()
        {
            var result = await _handler.Handle(
                new GetWaitlistByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<WaitlistDto>>();
        }

        [Fact]
        public async Task GetNonExistingWaitlist()
        {
            _id = 0;
            var result = await _handler.Handle(
                new GetWaitlistByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<WaitlistDto>>();

            result.Value.ShouldBeNull();
        }
    }
}

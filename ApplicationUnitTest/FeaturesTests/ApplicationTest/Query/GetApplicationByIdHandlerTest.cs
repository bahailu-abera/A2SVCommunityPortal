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
    public class GetApplicationByIdQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id;
        private readonly GetApplicationByIdQueryHandler _handler;

        public GetApplicationByIdQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 1;
            _handler = new GetApplicationByIdQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetApplicationById()
        {
            var result = await _handler.Handle(
                new GetApplicationByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<ApplicationDto>>();
            result.Value.Id.ShouldBe(_id);
        }

        [Fact]
        public async Task GetNonExistingApplication()
        {
            _id = 0;
            var result = await _handler.Handle(
                new GetApplicationByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<ApplicationDto>>();

            result.Value.ShouldBeNull();
        }
    }
}

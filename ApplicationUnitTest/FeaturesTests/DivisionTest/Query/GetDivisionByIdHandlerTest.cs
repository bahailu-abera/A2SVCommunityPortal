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
    public class GetDivisionQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private int _id;
        private readonly GetDivisionByIdQueryHandler _handler;

        public GetDivisionQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 1;
            _handler = new GetDivisionByIdQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetDivisionById()
        {
            var result = await _handler.Handle(
                new GetDivisionByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<DivisionDto>>();
            result.Value.Id.ShouldBe(_id);
        }

        [Fact]
        public async Task GetNonExistingDivision()
        {
            _id = 0;
            var result = await _handler.Handle(
                new GetDivisionByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<DivisionDto>>();

            result.Value.ShouldBeNull();
        }
    }
}

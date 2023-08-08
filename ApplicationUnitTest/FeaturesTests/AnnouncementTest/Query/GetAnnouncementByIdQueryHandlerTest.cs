using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Announcements.Dtos;
using Application.Features.Announcements.Queries;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.AnnouncementTest.Query
{
    public class GetAnnouncementByIdQueryHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly GetAnnouncementByIdQueryHandler _handler;

        public GetAnnouncementByIdQueryHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new GetAnnouncementByIdQueryHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task GetValidAnnouncement()
        {
            var result = await _handler.Handle(
                new GetAnnouncementByIdQuery() { Id = 1 },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<AnnouncementDto>>();
        }

        [Fact]
        public async Task GetInValidAnnouncement()
        {
            var result = await _handler.Handle(
                new GetAnnouncementByIdQuery() { Id = -1 },
                CancellationToken.None
            );

            result.Value.ShouldBe(null);
        }
    }
}

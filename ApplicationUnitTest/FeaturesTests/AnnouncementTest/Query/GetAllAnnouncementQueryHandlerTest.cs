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
    public class GetAllAnnouncementQueryHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly GetAllAnnouncementQueryHandler _handler;

        public GetAllAnnouncementQueryHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new GetAllAnnouncementQueryHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task GetAllAnnouncements()
        {
            var result = await _handler.Handle(
                new GetAllAnnouncementQuery() { },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<List<AnnouncementDto>>>();
        }
    }
}

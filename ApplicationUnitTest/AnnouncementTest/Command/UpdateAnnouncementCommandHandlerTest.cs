using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Announcements.Command;
using Application.Features.Announcements.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.AnnouncementTest.Command
{
    public class UpdateAnnouncementCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly UpdateAnnouncementCommandHandler _handler;
        private readonly UpdateAnnouncementDto _announcementDto;

        public UpdateAnnouncementCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new UpdateAnnouncementCommandHandler(_mockUnitOfWork.Object, _mapper);

            _announcementDto = new UpdateAnnouncementDto
            {
                Title = "test title",
                Description = "test description",
            };
        }

        [Fact]
        public async Task UpdateValidAnnouncement()
        {
            _announcementDto.Id = 1;
            _announcementDto.Title = "updated title";

            var result = await _handler.Handle(
                new UpdateAnnouncementCommand() { Announcement = _announcementDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var announcement = await _mockUnitOfWork.Object.AnnouncementRepository.GetByIdAsync(1);

            announcement.Title.ShouldBe("updated title");
        }

        [Fact]
        public async Task UpdateInValidAnnouncement()
        {
            _announcementDto.Id = -1;
            _announcementDto.Title = "updated title";

            var result = await _handler.Handle(
                new UpdateAnnouncementCommand() { Announcement = _announcementDto },
                CancellationToken.None
            );

            result.ShouldBe(null);
        }
    }
}

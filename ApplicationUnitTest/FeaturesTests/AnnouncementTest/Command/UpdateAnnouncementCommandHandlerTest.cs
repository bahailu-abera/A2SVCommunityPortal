using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Announcements.Commands;
using Application.Features.Announcements.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using MediatR;
using Moq;
using Shouldly;


namespace ApplicationUnitTest.FeaturesTests.AnnouncementTest.Command
{
    public class UpdateAnnouncementCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly UpdateAnnouncementCommandHandler _handler;
        private readonly UpdateAnnouncementDto _blogDto;

        public UpdateAnnouncementCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new UpdateAnnouncementCommandHandler(_mockUnitOfWork.Object, _mapper);

            _blogDto = new UpdateAnnouncementDto
            {
                Title = "test title",
                Description = "test description",
            };
        }

        [Fact]
        public async Task UpdateValidAnnouncement()
        {
            _blogDto.Id = 1;
            _blogDto.Title = "updated title";

            var result = await _handler.Handle(new UpdateAnnouncementCommand() { Announcement = _blogDto }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var blog = await _mockUnitOfWork.Object.AnnouncementRepository.GetByIdAsync(1);

            blog.Title.ShouldBe("updated title");
        }

        [Fact]
        public async Task UpdateInValidAnnouncement()
        {
            _blogDto.Id = -1;
            _blogDto.Title = "updated title";

            var result = await _handler.Handle(new UpdateAnnouncementCommand() { Announcement = _blogDto }, CancellationToken.None);

            result.ShouldBe(null);
        }
    }
}

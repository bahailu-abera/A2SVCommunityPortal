using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Announcements.Commands;
using Application.UnitTest.Mocks;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.AnnouncementTest.Command
{
    public class DeleteAnnouncementCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly DeleteAnnouncementCommandHandler _handler;

        public DeleteAnnouncementCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            _handler = new DeleteAnnouncementCommandHandler(_mockUnitOfWork.Object);
        }

        [Fact]
        public async Task DeleteValidAnnouncement()
        {
            var result = await _handler.Handle(
                new DeleteAnnouncementCommand() { Id = 1 },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<Unit>>();

            var blog = await _mockUnitOfWork.Object.AnnouncementRepository.GetByIdAsync(1);
            blog.ShouldBe(null);
        }

        [Fact]
        public async Task DeleteInValidAnnouncement()
        {
            var blogs = await _mockUnitOfWork.Object.AnnouncementRepository.GetAllAsync();
            int blogsCount = blogs.Count();

            var result = await _handler.Handle(
                new DeleteAnnouncementCommand() { Id = -1 },
                CancellationToken.None
            );
            result.ShouldBe(null);

            blogs = await _mockUnitOfWork.Object.AnnouncementRepository.GetAllAsync();

            blogs.Count().ShouldBe(blogsCount);
        }
    }
}

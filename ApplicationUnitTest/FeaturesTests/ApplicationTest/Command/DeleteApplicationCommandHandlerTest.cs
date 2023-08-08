using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntities.Commands;
using Application.UnitTest.Mocks;
using MediatR;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.ApplicationTest.Command
{
    public class DeleteApplicationCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long Id { get; set; }
        private readonly DeleteApplicationCommandHandler _handler;

        public DeleteApplicationCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();

            Id = 2;

            _handler = new DeleteApplicationCommandHandler(_mockRepo.Object);
        }

        [Fact]
        public async Task DeleteApplication()
        {
            var result = await _handler.Handle(
                new DeleteApplicationCommand() { Id = Id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var applications = await _mockRepo.Object.ApplicationRepository.GetAllAsync();

            applications.Count().ShouldBe(1);
        }

        [Fact]
        public async Task Delete_Application_Doesnt_Exist()
        {
            Id = 0;
            var result = await _handler.Handle(
                new DeleteApplicationCommand() { Id = Id },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var applications = await _mockRepo.Object.ApplicationRepository.GetAllAsync();
            applications.Count().ShouldBe(2);
        }
    }
}

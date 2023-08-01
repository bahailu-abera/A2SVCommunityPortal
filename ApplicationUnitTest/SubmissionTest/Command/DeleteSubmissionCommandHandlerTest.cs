using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Submissions.Command;
using Application.UnitTest.Mocks;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.SubmissionTest.Command
{
    public class DeleteSubmissionCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id { get; set; }
        private readonly DeleteSubmissionCommandHandler _handler;

        public DeleteSubmissionCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();

            _id = 2;

            _handler = new DeleteSubmissionCommandHandler(_mockRepo.Object);
        }

        [Fact]
        public async Task DeleteSubmission()
        {
            var result = await _handler.Handle(
                new DeleteSubmissionCommand() { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var Submissions = await _mockRepo.Object.SubmissionRepository.GetAllAsync();

            Submissions.Count().ShouldBe(1);
        }

        [Fact]
        public async Task Delete_Submission_Doesnt_Exist()
        {
            _id = 0;
            var result = await _handler.Handle(
                new DeleteSubmissionCommand() { Id = _id },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var Submissions = await _mockRepo.Object.SubmissionRepository.GetAllAsync();
            Submissions.Count().ShouldBe(2);
        }
    }
}

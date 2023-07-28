using System.Globalization;

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Submissions.Command;
using Application.Features.Submissions.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;
using Domain.Common;
using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.SubmissionTest.Command
{
    public class UpdateSubmissionCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly UpdateSubmissionDto _submissionDto;
        private readonly UpdateSubmissionCommandHandler _handler;

        public UpdateSubmissionCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _submissionDto = new UpdateSubmissionDto
            {
                Id = 1,
                ContestId = 2,
                AppUserId = "1",
                QuestionId = 2,
                Verdict = VerdictStatus.Accepted,
                When = DateTime.ParseExact(
                    "20/02/2023 00:00",
                    "dd/MM/yyyy hh:mm",
                    CultureInfo.InvariantCulture
                ),
                Link = "Submission link",
            };

            _handler = new UpdateSubmissionCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task UpdateSubmission()
        {
            var result = await _handler.Handle(
                new UpdateSubmissionCommand() { Submission = _submissionDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();
        }

        [Fact]
        public async Task update_With_Invalid_SubmissionId()
        {
            _submissionDto.Id = -1;
            var result = await _handler.Handle(
                new UpdateSubmissionCommand() { Submission = _submissionDto },
                CancellationToken.None
            );
            result.ShouldBe(null);
        }
    }
}

using System.Globalization;

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Submissions.Command;
using Application.Features.Submissions.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Domain.Common;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.SubmissionTest.Command
{
    public class CreateSubmissionCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;

        private readonly CreateSubmissionDto _submissionDto;
        private readonly CreateSubmissionCommandHandler _handler;

        public CreateSubmissionCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _submissionDto = new CreateSubmissionDto
            {
                ContestId = 1,
                AppUserId = "userid",
                QuestionId = 1,
                Verdict = VerdictStatus.Accepted,
                When = DateTime.ParseExact(
                    "20/02/2023 00:00",
                    "dd/MM/yyyy hh:mm",
                    CultureInfo.InvariantCulture
                ),
                Link = "Submission link",
            };

            _handler = new CreateSubmissionCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task CreateSubmission()
        {
            var result = await _handler.Handle(
                new CreateSubmissionCommand() { Submission = _submissionDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();
            result.IsSuccess.ShouldBeTrue();

            var Submissions = await _mockUnitOfWork.Object.SubmissionRepository.GetAllAsync();
            Submissions.Count().ShouldBe(3);
        }

        [Fact]
        public async Task InvalidSubmissionAdded()
        {
            _submissionDto.Link = null;
            await _handler.Handle(
                new CreateSubmissionCommand() { Submission = _submissionDto },
                CancellationToken.None
            );

            var tasks = await _mockUnitOfWork.Object.SubmissionRepository.GetAllAsync();

            tasks.Count().ShouldBe(2);
        }
    }
}

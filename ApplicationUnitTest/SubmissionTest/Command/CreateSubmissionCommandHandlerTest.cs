
using System.Globalization;
using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Submissions.Command;
using Application.Features.Submissions.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.SubmissionTest.Command
{
    public class CreateSubmissionCommandHandlerTest
    {

        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;

        private readonly CreateSubmissionDto _SubmissionDto;
        private readonly CreateSubmissionCommandHandler _handler;


        public CreateSubmissionCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();


            _SubmissionDto = new CreateSubmissionDto
            {
                ContestId = 1,
                AppUserId = "userid",
                QuestionId = 1,
                Verdict = "This is verdiction",
                When = DateTime.ParseExact("20/02/2023 00:00", "dd/MM/yyyy hh:mm", CultureInfo.InvariantCulture),
                Link = "Submission link",
            };

            _handler = new CreateSubmissionCommandHandler(_mockUnitOfWork.Object, _mapper);

        }


        [Fact]
        public async Task CreateSubmission()
        {
            var result = await _handler.Handle(new CreateSubmissionCommand() { Submission = _SubmissionDto }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<long>>();
            result.IsSuccess.ShouldBeTrue();

            var Submissions = await _mockUnitOfWork.Object.SubmissionRepo.GetAllAsync();
            Submissions.Count().ShouldBe(3);
        }

        [Fact]
        public async Task InvalidSubmission_Added()
        {
            _SubmissionDto.Link = null;
            await _handler.Handle(new CreateSubmissionCommand() { Submission = _SubmissionDto }, CancellationToken.None);

            var tasks = await _mockUnitOfWork.Object.SubmissionRepo.GetAllAsync();

            tasks.Count().ShouldBe(2);

        }
    }
}






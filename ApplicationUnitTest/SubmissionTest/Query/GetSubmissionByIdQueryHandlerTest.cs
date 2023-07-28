using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Submissions.Dto;
using Application.Features.Submissions.Query;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.SubmissionTest.Query
{
    public class GetSubmissionByIdQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id;
        private readonly GetSubmissionByIdQueryHandler _handler;

        public GetSubmissionByIdQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 1;
            _handler = new GetSubmissionByIdQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetSubmissionById()
        {
            var result = await _handler.Handle(
                new GetSubmissionByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<SubmissionDto>>();
            result.Value.Id.ShouldBe(_id);
        }

        [Fact]
        public async Task GetNonExistingSubmission()
        {
            _id = 0;
            var result = await _handler.Handle(
                new GetSubmissionByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<SubmissionDto>>();
            result.Value.ShouldBeNull();
        }
    }
}

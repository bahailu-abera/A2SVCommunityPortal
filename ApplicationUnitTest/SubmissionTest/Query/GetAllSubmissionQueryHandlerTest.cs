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
    public class GetAllSubmissionQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private readonly GetAllSubmissionQueryHandler _handler;

        public GetAllSubmissionQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _handler = new GetAllSubmissionQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetAllSubmission()
        {
            var result = await _handler.Handle(new GetAllSubmissionQuery(), CancellationToken.None);

            result.ShouldBeOfType<CommonResponse<List<SubmissionDto>>>();
            result.Value.Count().ShouldBe(2);
        }
    }
}

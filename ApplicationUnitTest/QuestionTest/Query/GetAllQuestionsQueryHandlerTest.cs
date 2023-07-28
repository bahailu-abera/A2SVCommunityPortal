using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Questions.Dto;
using Application.Features.Questions.Query;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.QuestionTest.Query
{
    public class GetAllQuestionsQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private readonly GetAllQuestionsQueryHandler _handler;

        public GetAllQuestionsQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _handler = new GetAllQuestionsQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetAllQuestions()
        {
            var result = await _handler.Handle(new GetAllQuestionsQuery(), CancellationToken.None);
            result.IsSuccess.ShouldBeTrue();
            result.ShouldBeOfType<CommonResponse<List<QuestionDto>>>();
            result.Value.Count().ShouldBe(2);
        }
    }
}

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
    public class GetQuestionByIdQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id;
        private readonly GetQuestionByIdQueryHandler _handler;

        public GetQuestionByIdQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 1;
            _handler = new GetQuestionByIdQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetQuestionById()
        {
            var result = await _handler.Handle(
                new GetQuestionByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<QuestionDto>>();
            result.Value.Id.ShouldBe(_id);
        }

        [Fact]
        public async Task GetNonExistingQuestion()
        {
            _id = 0;
            var result = await _handler.Handle(
                new GetQuestionByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<QuestionDto>>();

            result.Value.ShouldBeNull();
        }
    }
}

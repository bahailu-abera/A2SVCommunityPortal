using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Questions.Command;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.QuestionTest.Command
{
    public class DeleteQuestionCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id { get; set; }

        private readonly DeleteQuestionCommandHandler _handler;

        public DeleteQuestionCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _id = 2;
            _mapper = mapperConfig.CreateMapper();

            _handler = new DeleteQuestionCommandHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task DeleteQuestion()
        {
            var result = await _handler.Handle(
                new DeleteQuestionCommand { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var questions = await _mockRepo.Object.QuestionsRepository.GetAllAsync();

            questions.Count().ShouldBe(1);
        }

        [Fact]
        public async Task Delete_Question_Doesnt_Exist()
        {
            _id = 0;
            var result = await _handler.Handle(
                new DeleteQuestionCommand { Id = _id },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var questions = await _mockRepo.Object.QuestionsRepository.GetAllAsync();
            questions.Count().ShouldBe(2);
        }
    }
}

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Questions.Command;
using Application.Features.Questions.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.QuestionTest.Command
{
    public class CreateQuestionCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly CreateQuestionDto _questionDto;
        private readonly CreateQuestionCommandHandler _handler;

        public CreateQuestionCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _questionDto = new CreateQuestionDto { Name = "Name", ContestId = 1 };

            _handler = new CreateQuestionCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task CreateQuestion()
        {
            var result = await _handler.Handle(
                new CreateQuestionCommand() { Question = _questionDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();

            var questions = await _mockUnitOfWork.Object.QuestionsRepository.GetAllAsync();
            questions.Count().ShouldBe(3);
        }

        [Fact]
        public async Task InvalidQuestion_Added()
        {
            var result = await _handler.Handle(
                new CreateQuestionCommand() { Question = _questionDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();

            var questions = await _mockUnitOfWork.Object.QuestionsRepository.GetAllAsync();
            questions.Count().ShouldBe(3);
        }
    }
}

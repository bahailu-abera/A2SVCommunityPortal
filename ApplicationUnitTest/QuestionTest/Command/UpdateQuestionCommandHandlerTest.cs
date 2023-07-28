using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Questions.Command;
using Application.Features.Questions.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.QuestionTest.Command
{
    public class UpdateQuestionCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly UpdateQuestionDto _questionDto;
        private readonly UpdateQuestionCommandHandler _handler;

        public UpdateQuestionCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _questionDto = new UpdateQuestionDto
            {
                Id = 1,
                Name = "Name Update",
                ContestId = 3
            };
            _handler = new UpdateQuestionCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task UpdateQuestion()
        {
            var result = await _handler.Handle(
                new UpdateQuestionCommand() { Question = _questionDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var questions = await _mockUnitOfWork.Object.QuestionsRepository.GetAllAsync();
            questions.Count().ShouldBe(2);
        }

        [Fact]
        public async Task InvalidQuestion_Updated()
        {
            _questionDto.Id = 0;
            var result = await _handler.Handle(
                new UpdateQuestionCommand() { Question = _questionDto },
                CancellationToken.None
            );
            result.IsSuccess.ShouldBe(false);

            var questions = await _mockUnitOfWork.Object.QuestionsRepository.GetAllAsync();
            questions.Count().ShouldBe(2);
        }
    }
}

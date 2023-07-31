using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Questions.Dto;
using Application.Features.Questions.Dto.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.Questions.Command
{
    public class UpdateQuestionCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateQuestionDto Question { get; set; }
    }

    public class UpdateQuestionCommandHandler
        : IRequestHandler<UpdateQuestionCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateQuestionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateQuestionCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateQuestionDtoValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(
                request.Question,
                cancellationToken
            );
            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var question = await _unitOfWork.QuestionsRepository.GetByIdAsync(request.Question.Id);
            if (question == null)
            {
                return null;
            }

            var Contest = await _unitOfWork.ContestsRepository.GetByIdAsync(
                request.Question.ContestId
            );
            _mapper.Map(request.Question, question);
            question.Contest = Contest;
            _mapper.Map(request.Question, question);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

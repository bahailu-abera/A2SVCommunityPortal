using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Questions.Dto;
using Application.Features.Questions.Dto.Validators;

using AutoMapper;

using Domain;

using MediatR;

namespace Application.Features.Questions.Command
{
    public class CreateQuestionCommand : IRequest<CommonResponse<long>>
    {
        public CreateQuestionDto Question { get; set; }
    }

    public class CreateQuestionCommandHandler
        : IRequestHandler<CreateQuestionCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateQuestionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(
            CreateQuestionCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateQuestionDtoValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(
                request.Question,
                cancellationToken
            );
            if (!validationResult.IsValid)
            {
                return CommonResponse<long>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var Contest = await _unitOfWork.ContestsRepository.GetByIdAsync(
                request.Question.ContestId
            );

            var question = _mapper.Map<Question>(request.Question);
            question.Contest = Contest;

            await _unitOfWork.QuestionsRepository.AddAsync(question);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<long>.Failure("Error while saving changes");
            }

            return CommonResponse<long>.Success(question.Id);
        }
    }
}

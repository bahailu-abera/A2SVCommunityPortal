using Application.Common;
using Application.Contracts.Persistence;

using AutoMapper;

using MediatR;

namespace Application.Features.Questions.Command
{
    public class DeleteQuestionCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteQuestionCommandHandler
        : IRequestHandler<DeleteQuestionCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteQuestionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            DeleteQuestionCommand request,
            CancellationToken cancellationToken
        )
        {
            var question = await _unitOfWork.QuestionsRepository.GetByIdAsync(request.Id);

            if (question == null)
            {
                return null;
            }

            _unitOfWork.QuestionsRepository.DeleteAsync(question);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

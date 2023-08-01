using Application.Common;
using Application.Contracts.Persistence;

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

        public DeleteQuestionCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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

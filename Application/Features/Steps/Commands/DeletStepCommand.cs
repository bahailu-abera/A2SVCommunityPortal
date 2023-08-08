using Application.Common;
using Application.Contracts.Persistence;

using MediatR;

namespace Application.Features.Steps.Commands
{
    public class DeleteStepCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteStepCommandHandler : IRequestHandler<DeleteStepCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteStepCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<Unit>> Handle(
            DeleteStepCommand request,
            CancellationToken cancellationToken
        )
        {
            var step = await _unitOfWork.StepRepository.GetByIdAsync(request.Id);
            if (step == null)
            {
                return null;
            }

            _unitOfWork.StepRepository.DeleteAsync(step);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while Deleting the object");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

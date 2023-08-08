using Application.Common;
using Application.Contracts.Persistence;

using MediatR;

namespace Application.Features.Contests.Commands
{
    public class DeleteContestCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteContestCommandHandler
        : IRequestHandler<DeleteContestCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteContestCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<Unit>> Handle(
            DeleteContestCommand request,
            CancellationToken cancellationToken
        )
        {
            var contest = await _unitOfWork.ContestsRepository.GetByIdAsync(request.Id);

            if (contest == null)
            {
                return null;
            }

            _unitOfWork.ContestsRepository.DeleteAsync(contest);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

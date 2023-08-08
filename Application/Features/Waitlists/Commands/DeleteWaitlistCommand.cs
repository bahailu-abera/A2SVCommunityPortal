using Application.Common;
using Application.Contracts.Persistence;

using MediatR;

namespace Application.Features.Waitlists.Commands
{
    public class DeleteWaitlistCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteWaitlistCommandHandler
        : IRequestHandler<DeleteWaitlistCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitofwork;

        public DeleteWaitlistCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitofwork = unitOfWork;
        }

        public async Task<CommonResponse<Unit>> Handle(
            DeleteWaitlistCommand request,
            CancellationToken cancellationToken
        )
        {
            var waitlist = await _unitofwork.WaitlistRepository.GetByIdAsync(request.Id);

            if (waitlist == null)
            {
                return null;
            }

            _unitofwork.WaitlistRepository.DeleteAsync(waitlist);

            if (await _unitofwork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

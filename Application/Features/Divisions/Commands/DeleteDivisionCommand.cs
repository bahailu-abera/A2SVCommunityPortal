using Application.Common;
using Application.Contracts.Persistence;

using MediatR;

namespace Application.Features.Divisions.Commands
{
    public class DeleteDivisionCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteDivisionCommandHandler
        : IRequestHandler<DeleteDivisionCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDivisionCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<Unit>> Handle(
            DeleteDivisionCommand request,
            CancellationToken cancellationToken
        )
        {
            var division = await _unitOfWork.DivisionsRepository.GetByIdAsync(request.Id);
            if (division == null)
            {
                return null;
            }

            _unitOfWork.DivisionsRepository.DeleteAsync(division);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

using Application.Common;
using Application.Contracts.Persistence;

using MediatR;

namespace Application.Features.ApplicationEntities.Commands
{
    public class DeleteApplicationCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteApplicationCommandHandler
        : IRequestHandler<DeleteApplicationCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitofwork;

        public DeleteApplicationCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitofwork = unitOfWork;
        }

        public async Task<CommonResponse<Unit>> Handle(
            DeleteApplicationCommand request,
            CancellationToken cancellationToken
        )
        {
            var application = await _unitofwork.ApplicationRepository.GetByIdAsync(request.Id);

            if (application == null)
            {
                return null;
            }

            _unitofwork.ApplicationRepository.DeleteAsync(application);

            if (await _unitofwork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

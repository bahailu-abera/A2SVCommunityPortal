using Application.Common;
using Application.Contracts.Persistence;

using MediatR;

namespace Application.Features.Announcements.Commands
{
    public class DeleteAnnouncementCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteAnnouncementCommandHandler
        : IRequestHandler<DeleteAnnouncementCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteAnnouncementCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<Unit>> Handle(
            DeleteAnnouncementCommand request,
            CancellationToken cancellationToken
        )
        {
            var announcement = await _unitOfWork.AnnouncementRepository.GetByIdAsync(request.Id);

            if (announcement == null)
            {
                return null;
            }

            _unitOfWork.AnnouncementRepository.DeleteAsync(announcement);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

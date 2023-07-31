using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Announcements.Dto;
using Application.Features.Announcements.Dto.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.Announcements.Command
{
    public class UpdateAnnouncementCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateAnnouncementDto Announcement { get; set; }
    }

    public class UpdateAnnouncementCommandHandler
        : IRequestHandler<UpdateAnnouncementCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateAnnouncementCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateAnnouncementCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateAnnouncementDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.Announcement,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var Announcement = await _unitOfWork.AnnouncementRepository.GetByIdAsync(
                request.Announcement.Id
            );

            if (Announcement == null)
            {
                return null;
            }

            _mapper.Map(request.Announcement, Announcement);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

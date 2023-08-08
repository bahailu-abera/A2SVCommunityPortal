using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Announcements.Dtos;
using AutoMapper;

using MediatR;

namespace Application.Features.Announcements.Queries
{
    public class GetAnnouncementByIdQuery : IRequest<CommonResponse<AnnouncementDto>>
    {
        public long Id { get; set; }
    }

    public class GetAnnouncementByIdQueryHandler
        : IRequestHandler<GetAnnouncementByIdQuery, CommonResponse<AnnouncementDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAnnouncementByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<AnnouncementDto>> Handle(
            GetAnnouncementByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var announcement = await _unitOfWork.AnnouncementRepository.GetByIdAsync(request.Id);

            var result = _mapper.Map<AnnouncementDto>(announcement);

            return CommonResponse<AnnouncementDto>.Success(result);
        }
    }
}

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Announcements.Dtos;
using AutoMapper;

using MediatR;

namespace Application.Features.Announcements.Queries
{
    public class GetAllAnnouncementQuery : IRequest<CommonResponse<List<AnnouncementDto>>> { }

    public class GetAllAnnouncementQueryHandler
        : IRequestHandler<GetAllAnnouncementQuery, CommonResponse<List<AnnouncementDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllAnnouncementQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<AnnouncementDto>>> Handle(
            GetAllAnnouncementQuery request,
            CancellationToken cancellationToken
        )
        {
            var announcement = await _unitOfWork.AnnouncementRepository.GetAllAsync();

            var result = _mapper.Map<List<AnnouncementDto>>(announcement);

            return CommonResponse<List<AnnouncementDto>>.Success(result);
        }
    }
}

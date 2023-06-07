using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntity.Dto;
using AutoMapper;
using MediatR;

namespace Application.Features.ApplicationEntity.Query
{
    public class GetApplicationByIdQuery : IRequest<CommonResponse<ApplicationDto>>
    {

        public long Id { get; set; }
    }

    public class GetApplicationByIdQueryHandler : IRequestHandler<GetApplicationByIdQuery, CommonResponse<ApplicationDto>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitofwork;
        public GetApplicationByIdQueryHandler(IMapper mapper, IUnitOfWork unitofwork)
        {
            _unitofwork = unitofwork;
            _mapper = mapper;

        }

        public async Task<CommonResponse<ApplicationDto>> Handle(GetApplicationByIdQuery request, CancellationToken cancellationToken)
        {
            var application = await _unitofwork.ApplicationRepo.GetByIdAsync(request.Id);
            var result = _mapper.Map<ApplicationDto>(application);

            return CommonResponse<ApplicationDto>.Success(result);
        }
    }
}
using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Submissions.Dto;

using AutoMapper;

using MediatR;

namespace Application.Features.Submissions.Query
{
    public class GetAllSubmissionQuery : IRequest<CommonResponse<List<SubmissionDto>>> { }

    public class GetAllSubmissionQueryHandler
        : IRequestHandler<GetAllSubmissionQuery, CommonResponse<List<SubmissionDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllSubmissionQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<SubmissionDto>>> Handle(
            GetAllSubmissionQuery request,
            CancellationToken cancellationToken
        )
        {
            var Submissions = await _unitOfWork.SubmissionRepository.GetAllPopulatedAsync();

            var result = _mapper.Map<List<SubmissionDto>>(Submissions);
            return CommonResponse<List<SubmissionDto>>.Success(result);
        }
    }
}

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Submissions.Dto;

using AutoMapper;

using MediatR;

namespace Application.Features.Submissions.Query
{
    public class GetSubmissionByIdQuery : IRequest<CommonResponse<SubmissionDto>>
    {
        public long Id { get; set; }
    }

    public class GetSubmissionByIdQueryHandler
        : IRequestHandler<GetSubmissionByIdQuery, CommonResponse<SubmissionDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetSubmissionByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<SubmissionDto>> Handle(
            GetSubmissionByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var Submission = await _unitOfWork.SubmissionRepository.GetByIdPopulatedAsync(
                request.Id
            );
            var result = _mapper.Map<SubmissionDto>(Submission);
            return CommonResponse<SubmissionDto>.Success(result);
        }
    }
}

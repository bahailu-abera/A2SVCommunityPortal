using Application.Common;
using Application.Contracts.Persistence;

using AutoMapper;

using MediatR;

namespace Application.Features.Submissions.Command
{
    public class DeleteSubmissionCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteSubmissionCommandHandler
        : IRequestHandler<DeleteSubmissionCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteSubmissionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            DeleteSubmissionCommand request,
            CancellationToken cancellationToken
        )
        {
            var submission = await _unitOfWork.SubmissionRepository.GetByIdAsync(request.Id);

            if (submission == null)
            {
                return null;
            }

            _unitOfWork.SubmissionRepository.DeleteAsync(submission);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

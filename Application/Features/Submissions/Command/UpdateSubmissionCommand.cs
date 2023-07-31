using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Submissions.Dto;
using Application.Features.Submissions.Dto.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.Submissions.Command
{
    public class UpdateSubmissionCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateSubmissionDto Submission { get; set; }
    }

    public class UpdateSubmissionCommandHandler
        : IRequestHandler<UpdateSubmissionCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateSubmissionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateSubmissionCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateSubmissionDtoValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(
                request.Submission,
                cancellationToken
            );
            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var Submission = await _unitOfWork.SubmissionRepository.GetByIdAsync(
                request.Submission.Id
            );
            if (Submission == null)
            {
                return null;
            }

            _mapper.Map(request.Submission, Submission);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

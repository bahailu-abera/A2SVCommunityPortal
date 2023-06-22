using Application.Common;
using Application.Contracts.Identity;
using Application.Contracts.Persistence;
using Application.Features.Submissions.Dto;
using Application.Features.Submissions.Dto.Validators;
using AutoMapper;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Submissions.Command
{
    public class CreateSubmissionCommand : IRequest<CommonResponse<long>>
    {
        public CreateSubmissionDto Submission { get; set; }
    }


    public class CreateSubmissionCommandHandler : IRequestHandler<CreateSubmissionCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateSubmissionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(CreateSubmissionCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateSubmissionDtoValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(request.Submission, cancellationToken);
            if (!validationResult.IsValid) return CommonResponse<long>.FailureWithError("Validation failed", validationResult.Errors);

            var user = await _unitOfWork.UserManager.FindByIdAsync(request.Submission.AppUserId);

            var submission = _mapper.Map<Submission>(request.Submission);
            submission.AppUserId = request.Submission.AppUserId;
            submission.AppUser = user;
            await _unitOfWork.SubmissionRepo.AddAsync(submission);

            if (await _unitOfWork.SaveAsync() == 0)
                return CommonResponse<long>.Failure("Error while saving changes");

            return CommonResponse<long>.Success(submission.Id);

        }
    }

}

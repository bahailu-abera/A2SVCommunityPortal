using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Group.Dto.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.Group.Command
{
    public class DeleteGroupCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteGroupCommandHandler
        : IRequestHandler<DeleteGroupCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteGroupCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            DeleteGroupCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new DeleteGroupCommandValidator(_unitOfWork);
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var group = await _unitOfWork.GroupRepository.GetByIdAsync(request.Id);

            _unitOfWork.GroupRepository.DeleteAsync(group);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

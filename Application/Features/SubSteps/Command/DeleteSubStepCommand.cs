using Application.Common;
using Application.Contracts.Persistence;

using AutoMapper;

using MediatR;

namespace Application.Features.SubSteps.Command
{
    public class DeleteSubStepCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteSubStepCommandHandler
        : IRequestHandler<DeleteSubStepCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteSubStepCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            DeleteSubStepCommand request,
            CancellationToken cancellationToken
        )
        {
            var subStep = await _unitOfWork.SubStepRepository.GetByIdAsync(request.Id);
            if (subStep == null)
            {
                return null;
            }

            _unitOfWork.SubStepRepository.DeleteAsync(subStep);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while deleting the object");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

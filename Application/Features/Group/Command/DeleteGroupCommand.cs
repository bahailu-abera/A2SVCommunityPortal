using Application.Common;
using Application.Contracts.Persistence;
using AutoMapper;
using MediatR;

namespace Application.Features.Groups.Command
{
    public class DeleteGroupCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }
    public class DeleteGroupCommandHandler : IRequestHandler<DeleteGroupCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteGroupCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(DeleteGroupCommand request, CancellationToken cancellationToken)
        {
            var group = await _unitOfWork.GroupRepo.GetByIdAsync(request.Id);
            if (group == null) return null;

            _unitOfWork.GroupRepo.DeleteAsync(group);

            if (await _unitOfWork.SaveAsync() == 0) return CommonResponse<Unit>.Failure("Error while saving changes");

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

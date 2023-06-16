using Application.Common;
using Application.Contracts.Persistence;
using AutoMapper;
using MediatR;

namespace Application.Features.Divisions.Command
{
    public class DeleteDivisionCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteDivisionCommandHandler : IRequestHandler<DeleteDivisionCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteDivisionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(DeleteDivisionCommand request, CancellationToken cancellationToken)
        {
            var division = await _unitOfWork.DivisionsRepo.GetByIdAsync(request.Id);
            if (division == null) return null;

            _unitOfWork.DivisionsRepo.DeleteAsync(division);

            if (await _unitOfWork.SaveAsync() == 0) return CommonResponse<Unit>.Failure("Error while saving changes");

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

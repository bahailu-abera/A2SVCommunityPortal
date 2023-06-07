using Application.Common;
using Application.Contracts.Persistence;
using AutoMapper;
using MediatR;

namespace Application.Features.Contests.Command
{
    public class DeleteContestCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }
    public class DeleteContestCommandHandler : IRequestHandler<DeleteContestCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteContestCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(DeleteContestCommand request, CancellationToken cancellationToken)
        {
            var contest = await _unitOfWork.ContestsRepo.GetByIdAsync(request.Id);
      
            if (contest == null) return null;

            _unitOfWork.ContestsRepo.DeleteAsync(contest);

            if (await _unitOfWork.SaveAsync() == 0)
                return CommonResponse<Unit>.Failure("Error while saving changes");

            return CommonResponse<Unit>.Success(Unit.Value);

        }
    }
}

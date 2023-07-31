using Application.Common;
using Application.Contracts.Persistence;

using AutoMapper;

using MediatR;

namespace Application.Features.Standings.Command
{
    public class DeleteStandingCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }

    public class DeleteStandingCommandHandler
        : IRequestHandler<DeleteStandingCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteStandingCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            DeleteStandingCommand request,
            CancellationToken cancellationToken
        )
        {
            var standing = await _unitOfWork.StandingsRepository.GetByIdAsync(request.Id);

            if (standing == null)
            {
                return null;
            }

            _unitOfWork.StandingsRepository.DeleteAsync(standing);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

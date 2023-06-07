using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dto;
using Application.Features.Contests.Dto.Validators;
using AutoMapper;
using MediatR;

namespace Application.Features.Contests.Command
{
    public class UpdateContestCommand:IRequest<CommonResponse<Unit>>
    {
        public UpdateContestDto Contest { get; set; }
    }
    public class UpdateContestCommandHandler : IRequestHandler<UpdateContestCommand, CommonResponse<Unit>>
    {
        private readonly IAppDbContext _context;
        private readonly IMapper _mapper;

        public UpdateContestCommandHandler(IAppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(UpdateContestCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateContestDtoValidator();
            var validationResult = validator.ValidateAsync(request.Contest, cancellationToken);
            if (validationResult == null) return CommonResponse<Unit>.FailureWithError("Validation failed", validationResult.Result);

            var contest = await _context.Contests.FindAsync(request.Contest.Id);
            if (contest == null) return null;

            _mapper.Map(request.Contest,contest); 

            if (await _context.SaveChangesAsync(cancellationToken) == 0) return CommonResponse<Unit>.Failure("Error while saving changes");

            return CommonResponse<Unit>.Success(Unit.Value);

        }
    }
}

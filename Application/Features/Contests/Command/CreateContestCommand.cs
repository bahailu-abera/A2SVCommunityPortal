using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Dto;
using Application.Features.Contests.Dto.Validators;
using AutoMapper;
using Domain;
using MediatR;

namespace Application.Features.Contests.Command
{
    public class CreateContestCommand:IRequest<CommonResponse<long>>
    {
        public CreateContestDto Contest { get; set; }
    }

    public class CreateContestCommandHandler : IRequestHandler<CreateContestCommand, CommonResponse<long>>
    {
        private readonly IAppDbContext _context;
        private readonly IMapper _mapper;

        public CreateContestCommandHandler(IAppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(CreateContestCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateContestDtoValidator();
            var validationResult = validator.ValidateAsync(request.Contest, cancellationToken);
            if (validationResult == null) return  CommonResponse<long>.FailureWithError("Validation failed", validationResult.Result);

            var contest = _mapper.Map<Contest>(request.Contest);
            _context.Contests.Add(contest);

            if (await _context.SaveChangesAsync(cancellationToken) == 0) return CommonResponse<long>.Failure("Error while saving changes");

            return CommonResponse<long>.Success(contest.Id);

        }
    }

}

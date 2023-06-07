using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntity.Dto;
using Application.Features.ApplicationEntity.Dto.Validators;
using AutoMapper;
using MediatR;

namespace Application.Features.ApplicationEntity.Command
{
    public class UpdateApplicationCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateApplicationDto Application { get; set; }


    }

    public class UpdateApplicationCommandHandler : IRequestHandler<UpdateApplicationCommand, CommonResponse<Unit>>
    {
        private readonly IMapper _mapper;
        private readonly IAppDbContext _context;
        public UpdateApplicationCommandHandler(IMapper mapper, IAppDbContext context)
        {
            _context = context;
            _mapper = mapper;

        }

        public async Task<CommonResponse<Unit>> Handle(UpdateApplicationCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateApplicationDtoValidator();
            var validationResult = validator.ValidateAsync(request.Application, cancellationToken);
            if (validationResult == null) return CommonResponse<Unit>.FailureWithError("Validation failed", validationResult.Result);

            var application = await _context.Applications.FindAsync(request.Application.Id);
            if (application == null) return null;

            _mapper.Map(request.Application, application);

            if (await _context.SaveChangesAsync(cancellationToken) == 0) return CommonResponse<Unit>.Failure("Error while saving changes");

            return CommonResponse<Unit>.Success(Unit.Value);

        }
    }
}
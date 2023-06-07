using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntity.Dto;
using Application.Features.ApplicationEntity.Dto.Validators;
using AutoMapper;
using Domain;
using MediatR;

namespace Application.Features.ApplicationEntity.Command
{
    public class CreateApplicationCommand : IRequest<CommonResponse<long>>
    {
        public CreateApplicationDto Application { get; set; }



    }
    public class CreateApplicationCommandHandler : IRequestHandler<CreateApplicationCommand, CommonResponse<long>>
    {
        private readonly IMapper _mapper;
        private readonly IAppDbContext _context;

        public CreateApplicationCommandHandler(IMapper mapper, IAppDbContext context)
        {
            _context = context;
            _mapper = mapper;

        }
        public async Task<CommonResponse<long>> Handle(CreateApplicationCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateApplicationDtoValidator();
            var validationResult = await validator.ValidateAsync(request.Application, cancellationToken);
            if (validationResult == null) return CommonResponse<long>.FailureWithError("Validation failed", validationResult);
            var application = _mapper.Map<Domain.ApplicationEntity>(request.Application);
            _context.Applications.Add(application);
            if (await _context.SaveChangesAsync(cancellationToken) == 0) return CommonResponse<long>.Failure("Error while saving changes");

            return CommonResponse<long>.Success(application.Id);

        }
    }
}
using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntities.Dto;
using Application.Features.ApplicationEntities.Dto.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.ApplicationEntities.Command
{
    public class UpdateApplicationCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateApplicationDto Application { get; set; }
    }

    public class UpdateApplicationCommandHandler
        : IRequestHandler<UpdateApplicationCommand, CommonResponse<Unit>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitofwork;

        public UpdateApplicationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitofwork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateApplicationCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateApplicationDtoValidator();

            var validationResult = await validator.ValidateAsync(
                request.Application,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError("Validation failed", validationResult);
            }

            var application = await _unitofwork.ApplicationRepository.GetByIdAsync(
                request.Application.Id
            );

            if (application == null)
            {
                return null;
            }

            _mapper.Map(request.Application, application);

            if (await _unitofwork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

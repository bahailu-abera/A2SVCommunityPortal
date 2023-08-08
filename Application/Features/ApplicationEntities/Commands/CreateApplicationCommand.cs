using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntities.Dtos;
using Application.Features.ApplicationEntities.Dtos.Validators;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.ApplicationEntities.Commands
{
    public class CreateApplicationCommand : IRequest<CommonResponse<long>>
    {
        public CreateApplicationDto Application { get; set; }
    }

    public class CreateApplicationCommandHandler
        : IRequestHandler<CreateApplicationCommand, CommonResponse<long>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public CreateApplicationCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(
            CreateApplicationCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateApplicationDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.Application,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<long>.FailureWithError("Validation failed", validationResult);
            }

            var application = _mapper.Map<ApplicationEntity>(request.Application);
            await _unitOfWork.ApplicationRepository.AddAsync(application);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<long>.Failure("Error while saving changes");
            }

            return CommonResponse<long>.Success(application.Id);
        }
    }
}

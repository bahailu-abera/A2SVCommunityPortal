using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.SubSteps.Dto;
using Application.Features.SubSteps.Dto.Validators;
using AutoMapper;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.SubSteps.Command
{
    public class CreateSubStepCommand:IRequest<CommonResponse<long>>
    {
        public CreateSubStepDto SubStep { get; set; }
    }

    public class CreateSubStepCommandHandler : IRequestHandler<CreateSubStepCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateSubStepCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(CreateSubStepCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateSubStepDtoValidator();
            var validationResult = await validator.ValidateAsync(request.SubStep, cancellationToken);
            if (!validationResult.IsValid) return  CommonResponse<long>.FailureWithError("Validation failed", validationResult.Errors);

            request.SubStep.IsCompleted = false;
            var subStep = _mapper.Map<SubStep>(request.SubStep);
            await _unitOfWork.SubStepRepo.AddAsync(subStep);

            try
            {
                await _unitOfWork.SaveAsync();
            }

            catch (DbUpdateException ex)
            {
                if (ex.InnerException is Npgsql.PostgresException postgresException && postgresException.SqlState == "23505")
                {
                    return CommonResponse<long>.Failure("Duplicate key value violation occurred: " + postgresException.Detail);
                }
                else
                {
                    return CommonResponse<long>.Failure("An error occurred while saving the entity changes: " + ex.InnerException?.Message);
                }
            }

            catch (Exception ex)
            {
                return CommonResponse<long>.Failure("An error occurred while saving the entity changes: " + ex.Message);
            }

            return CommonResponse<long>.Success(subStep.Id);

        }
    }

}

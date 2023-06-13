using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Steps.Dto;
using Application.Features.Steps.Dto.Validators;
using AutoMapper;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Steps.Command
{
    public class CreateStepCommand:IRequest<CommonResponse<long>>
    {
        public CreateStepDto Step { get; set; }
    }

    public class CreateStepCommandHandler : IRequestHandler<CreateStepCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateStepCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(CreateStepCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateStepDtoValidator();
            var validationResult = await validator.ValidateAsync(request.Step, cancellationToken);
            if (!validationResult.IsValid) return  CommonResponse<long>.FailureWithError("Validation failed", validationResult.Errors);

            var step = _mapper.Map<Step>(request.Step);
            step.IsCompleted = false;
            await _unitOfWork.StepRepo.AddAsync(step);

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

            return CommonResponse<long>.Success(step.Id);
        }
    }
}

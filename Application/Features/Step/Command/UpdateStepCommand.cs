using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Steps.Dto;
using Application.Features.Steps.Dto.Validators;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Steps.Command
{
    public class UpdateStepCommand:IRequest<CommonResponse<Unit>>
    {
        public UpdateStepDto Step { get; set; }
    }

    public class UpdateStepCommandHandler : IRequestHandler<UpdateStepCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateStepCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(UpdateStepCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateStepDtoValidator();
            var validationResult = await validator.ValidateAsync(request.Step, cancellationToken);
            if (!validationResult.IsValid) return CommonResponse<Unit>.FailureWithError("Validation failed", validationResult.Errors);

            var step = await _unitOfWork.StepRepo.GetByIdAsync(request.Step.Id);
            if (step == null) return null;

            _mapper.Map(request.Step, step);

            try
            {
                await _unitOfWork.SaveAsync();
            }

            catch (DbUpdateException ex)
            {
                if (ex.InnerException is Npgsql.PostgresException postgresException && postgresException.SqlState == "23505")
                {
                    return CommonResponse<Unit>.Failure("Duplicate key value violation occurred: " + postgresException.Detail);
                }
                else
                {
                    return CommonResponse<Unit>.Failure("An error occurred while saving the entity changes: " + ex.InnerException?.Message);
                }
            }

            catch (Exception ex)
            {
                return CommonResponse<Unit>.Failure("An error occurred while saving the entity changes: " + ex.Message);
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

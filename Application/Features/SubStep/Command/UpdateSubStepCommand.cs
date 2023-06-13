using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.SubSteps.Dto;
using Application.Features.SubSteps.Dto.Validators;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.SubSteps.Command
{
    public class UpdateSubStepCommand:IRequest<CommonResponse<Unit>>
    {
        public UpdateSubStepDto SubStep { get; set; }
    }

    public class UpdateSubStepCommandHandler : IRequestHandler<UpdateSubStepCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateSubStepCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(UpdateSubStepCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateSubStepDtoValidator();
            var validationResult = await validator.ValidateAsync(request.SubStep, cancellationToken);
            if (!validationResult.IsValid) return CommonResponse<Unit>.FailureWithError("Validation failed", validationResult.Errors);

            var subStep = await _unitOfWork.SubStepRepo.GetByIdAsync(request.SubStep.Id);
            if (subStep == null) return null;

            _mapper.Map(request.SubStep, subStep);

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

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Divisions.Dtos;
using Application.Features.Divisions.Dtos.Validators;

using AutoMapper;

using MediatR;

namespace Application.Features.Divisions.Commands
{
    public class UpdateDivisionCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateDivisionDto Division { get; set; }
    }

    public class UpdateDivisionCommandHandler
        : IRequestHandler<UpdateDivisionCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateDivisionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateDivisionCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateDivisionDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.Division,
                cancellationToken
            );
            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var division = await _unitOfWork.DivisionsRepository.GetByIdAsync(request.Division.Id);
            if (division == null)
            {
                return null;
            }

            _mapper.Map(request.Division, division);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

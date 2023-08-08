using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Divisions.Dtos;
using Application.Features.Divisions.Dtos.Validators;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Divisions.Commands
{
    public class CreateDivisionCommand : IRequest<CommonResponse<long>>
    {
        public CreateDivisionDto Division { get; set; }
    }

    public class CreateDivisionCommandHandler
        : IRequestHandler<CreateDivisionCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateDivisionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(
            CreateDivisionCommand request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateDivisionDtoValidator();
            var validationResult = await validator.ValidateAsync(
                request.Division,
                cancellationToken
            );
            if (!validationResult.IsValid)
            {
                return CommonResponse<long>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var division = _mapper.Map<Division>(request.Division);
            await _unitOfWork.DivisionsRepository.AddAsync(division);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<long>.Failure("Error while saving changes");
            }

            return CommonResponse<long>.Success(division.Id);
        }
    }
}

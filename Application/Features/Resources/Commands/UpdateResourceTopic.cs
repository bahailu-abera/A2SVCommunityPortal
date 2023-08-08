using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Resources.Dtos;
using Application.Features.Resources.Dtos.Validations;

using AutoMapper;

using MediatR;

namespace Application.Features.Resources.Commands
{
    public class UpdateResourceTopic : IRequest<CommonResponse<Unit>>
    {
        public UpdateResourceTopicDto UpdateResourceTopicDto { get; set; }
    }

    public class UpdateResourceTopicHandler
        : IRequestHandler<UpdateResourceTopic, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateResourceTopicHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(
            UpdateResourceTopic request,
            CancellationToken cancellationToken
        )
        {
            var validator = new UpdateResourceTopicValidator();
            var validationResult = await validator.ValidateAsync(request.UpdateResourceTopicDto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return CommonResponse<Unit>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var resourceTopic = await _unitOfWork.ResourceTopicRepository.GetByIdAsync(
                request.UpdateResourceTopicDto.Id
            );

            if (resourceTopic == null)
            {
                return null;
            }

            _mapper.Map(request.UpdateResourceTopicDto, resourceTopic);
            _unitOfWork.ResourceTopicRepository.UpdateAsync(resourceTopic);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<Unit>.Failure("Error while saving changes");
            }

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

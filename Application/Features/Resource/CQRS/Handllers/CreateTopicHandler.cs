using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Resource.CQRS.Commands;
using Application.Features.Resource.Dto.Validation;

using AutoMapper;

using Domain;

using MediatR;

namespace Application.Features.Resource.CQRS.Handllers
{
    public class CreateTopicHandler : IRequestHandler<CreateResourceTopic, CommonResponse<long>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public CreateTopicHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<CommonResponse<long>> Handle(
            CreateResourceTopic request,
            CancellationToken cancellationToken
        )
        {
            var validator = new CreateResourceTopicValidator();
            var validationResult = await validator.ValidateAsync(
                request.ResourceTopic,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return CommonResponse<long>.FailureWithError(
                    "Validation failed",
                    validationResult.Errors
                );
            }

            var resourceTopic = _mapper.Map<ResourceTopic>(request.ResourceTopic);
            await _unitOfWork.ResourceTopicRepository.AddAsync(resourceTopic);

            if (await _unitOfWork.SaveAsync() == 0)
            {
                return CommonResponse<long>.Failure("Error while saving changes");
            }

            return CommonResponse<long>.Success(resourceTopic.Id);
        }
    }
}

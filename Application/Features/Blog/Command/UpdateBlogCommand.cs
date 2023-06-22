using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Blogs.Dto;
using Application.Features.Blogs.Dto.Validators;
using AutoMapper;
using MediatR;

namespace Application.Features.Blogs.Command
{
    public class UpdateBlogCommand : IRequest<CommonResponse<Unit>>
    {
        public UpdateBlogDto Blog { get; set; }
    }

    public class UpdateBlogCommandHandler : IRequestHandler<UpdateBlogCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateBlogCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(UpdateBlogCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateBlogDtoValidator();
            var validationResult = await validator.ValidateAsync(request.Blog, cancellationToken);
            if (!validationResult.IsValid) return CommonResponse<Unit>.FailureWithError("Validation failed", validationResult.Errors);

            var Blog = await _unitOfWork.BlogRepo.GetByIdAsync(request.Blog.Id);
            if (Blog == null) return null;

            _mapper.Map(request.Blog, Blog);

            if (await _unitOfWork.SaveAsync() == 0) return CommonResponse<Unit>.Failure("Error while saving changes");

            return CommonResponse<Unit>.Success(Unit.Value);

        }
    }
}

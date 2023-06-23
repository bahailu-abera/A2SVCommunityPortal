using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Blogs.Dto;
using Application.Features.Blogs.Dto.Validators;
using Application.Features.Notification.Dto;
using AutoMapper;
using Domain;
using MediatR;

namespace Application.Features.Blogs.Command
{
    public class CreateBlogCommand : IRequest<CommonResponse<long>>
    {
        public CreateBlogDto Blog { get; set; }
    }

    public class CreateBlogCommandHandler : IRequestHandler<CreateBlogCommand, CommonResponse<long>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateBlogCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<long>> Handle(CreateBlogCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateBlogDtoValidator();
            var validationResult = await validator.ValidateAsync(request.Blog, cancellationToken);
            if (!validationResult.IsValid) return CommonResponse<long>.FailureWithError("Validation failed", validationResult.Errors);

            var Blog = _mapper.Map<Blog>(request.Blog);
            await _unitOfWork.BlogRepo.AddAsync(Blog);

            var users = _unitOfWork.UserManager.Users;

            foreach(var user in users)
            {
                var notification = new Domain.Notification()
                {
                    Title = Blog.Title,
                    UserId = user.Id,
                    Content = Blog.Description
                };

                await _unitOfWork.NotificationRepo.AddAsync(notification);

            }

            if (await _unitOfWork.SaveAsync() > 0)
                return CommonResponse<long>.Success(Blog.Id);

            return CommonResponse<long>.Failure("Error while saving changes");

        }
    }

}

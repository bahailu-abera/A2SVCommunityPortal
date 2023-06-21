using Application.Common;
using Application.Contracts.Persistence;
using AutoMapper;
using MediatR;

namespace Application.Features.Blogs.Command
{
    public class DeleteBlogCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }
    public class DeleteBlogCommandHandler : IRequestHandler<DeleteBlogCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeleteBlogCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<Unit>> Handle(DeleteBlogCommand request, CancellationToken cancellationToken)
        {
            var Blog = await _unitOfWork.BlogRepo.GetByIdAsync(request.Id);
            if (Blog == null) return null;

            _unitOfWork.BlogRepo.DeleteAsync(Blog);

            if (await _unitOfWork.SaveAsync() == 0) return CommonResponse<Unit>.Failure("Error while saving changes");

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }
}

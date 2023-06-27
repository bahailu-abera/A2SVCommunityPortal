using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Blogs.Dto;
using AutoMapper;
using MediatR;

namespace Application.Features.Blogs.Query
{
    public class GetBlogByIdQuery : IRequest<CommonResponse<BlogDto>>
    {
        public long Id { get; set; }
    }

    public class GetBlogByIdQueryHandler : IRequestHandler<GetBlogByIdQuery, CommonResponse<BlogDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetBlogByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<CommonResponse<BlogDto>> Handle(GetBlogByIdQuery request, CancellationToken cancellationToken)
        {
            var Blog = await _unitOfWork.BlogRepo.GetByIdAsync(request.Id);
            var result = _mapper.Map<BlogDto>(Blog);
            return CommonResponse<BlogDto>.Success(result);
        }
    }
}

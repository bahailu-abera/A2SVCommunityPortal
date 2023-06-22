using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Blogs.Dto;
using AutoMapper;
using MediatR;

namespace Application.Features.Blogs.Query
{
    public class GetAllBlogQuery : IRequest<CommonResponse<List<BlogDto>>>
    {
    }

    public class GetAllBlogQueryHandler : IRequestHandler<GetAllBlogQuery, CommonResponse<List<BlogDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllBlogQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<CommonResponse<List<BlogDto>>> Handle(GetAllBlogQuery request, CancellationToken cancellationToken)
        {
            var Blog = await _unitOfWork.BlogRepo.GetAllAsync();

            var result = _mapper.Map<List<BlogDto>>(Blog);
            return CommonResponse<List<BlogDto>>.Success(result);
        }
    }
}

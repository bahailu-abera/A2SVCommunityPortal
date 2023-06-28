using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Resource.CQRS.Queries;
using Application.Features.Resource.DTOs;
using AutoMapper;
using MediatR;

namespace Application.Features.Resource.CQRS.Handllers
{
    public class GetResourceHandler : IRequestHandler<GetResourceById, CommonResponse<ResourceDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetResourceHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<ResourceDto>> Handle(GetResourceById request, CancellationToken cancellationToken)
        {
            var resource = await _unitOfWork.ResourceRepository.GetByIdAsync(request.Id);
            if (resource == null) return null;

            var resourceDto = _mapper.Map<ResourceDto>(resource);

            return CommonResponse<ResourceDto>.Success(resourceDto);
        }
    }
}

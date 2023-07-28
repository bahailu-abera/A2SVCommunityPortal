using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Questions.Dto;

using AutoMapper;

using MediatR;

namespace Application.Features.Questions.Query
{
    public class GetQuestionByIdQuery : IRequest<CommonResponse<QuestionDto>>
    {
        public long Id { get; set; }
    }

    public class GetQuestionByIdQueryHandler
        : IRequestHandler<GetQuestionByIdQuery, CommonResponse<QuestionDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetQuestionByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<QuestionDto>> Handle(
            GetQuestionByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var question = await _unitOfWork.QuestionsRepository.GetByIdPopulatedAsync(request.Id);
            var result = _mapper.Map<QuestionDto>(question);
            return CommonResponse<QuestionDto>.Success(result);
        }
    }
}

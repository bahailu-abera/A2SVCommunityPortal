using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Questions.Dto;

using AutoMapper;

using MediatR;

namespace Application.Features.Questions.Query
{
    public class GetAllQuestionsQuery : IRequest<CommonResponse<List<QuestionDto>>> { }

    public class GetAllQuestionsQueryHandler
        : IRequestHandler<GetAllQuestionsQuery, CommonResponse<List<QuestionDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllQuestionsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommonResponse<List<QuestionDto>>> Handle(
            GetAllQuestionsQuery request,
            CancellationToken cancellationToken
        )
        {
            var questions = await _unitOfWork.QuestionsRepository.GetAllPopulatedAsync();

            var result = _mapper.Map<List<QuestionDto>>(questions);
            return CommonResponse<List<QuestionDto>>.Success(result);
        }
    }
}

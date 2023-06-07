using Application.Common;
using Application.Contracts.Persistence;
using AutoMapper;
using MediatR;

namespace Application.Features.ApplicationEntity.Command
{
    public class DeleteApplicationCommand : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }



    }

    public class DeleteApplicationCommandHandler : IRequestHandler<DeleteApplicationCommand, CommonResponse<Unit>>
    {
        private readonly IUnitOfWork _unitofwork;
        private readonly IMapper _maper;

        public DeleteApplicationCommandHandler(IMapper maper, IUnitOfWork unitOfWork)
        {
            _maper = maper;
            _unitofwork = unitOfWork;

        }
        public async Task<CommonResponse<Unit>> Handle(DeleteApplicationCommand request, CancellationToken cancellationToken)
        {
            var application = await _unitofwork.ApplicationRepo.GetByIdAsync(request.Id);

            if (application == null) return null;

            _unitofwork.ApplicationRepo.DeleteAsync(application);

            if (await _unitofwork.SaveAsync() == 0) return CommonResponse<Unit>.Failure("Error while saving changes");

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }

}
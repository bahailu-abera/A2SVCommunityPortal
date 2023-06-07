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
        private readonly IAppDbContext _context;
        private readonly IMapper _maper;

        public DeleteApplicationCommandHandler(IMapper maper, IAppDbContext context)
        {
            _maper = maper;
            _context = context;

        }
        public async Task<CommonResponse<Unit>> Handle(DeleteApplicationCommand request, CancellationToken cancellationToken)
        {
            var application = await _context.Applications.FindAsync(request.Id);

            if (application == null) return null;

            _context.Applications.Remove(application);

            if (await _context.SaveChangesAsync(cancellationToken) == 0) return CommonResponse<Unit>.Failure("Error while saving changes");

            return CommonResponse<Unit>.Success(Unit.Value);
        }
    }

}
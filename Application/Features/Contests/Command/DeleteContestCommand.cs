using Application.Common;
using Application.Contracts.Persistence;
using MediatR;

namespace Application.Features.Contests.Command
{
    public class DeleteContestCommnad : IRequest<CommonResponse<Unit>>
    {
        public long Id { get; set; }
    }
    public class DeleteContestCommandHandler : IRequestHandler<DeleteContestCommnad, CommonResponse<Unit>>
    {
        private readonly IAppDbContext _context;

        public DeleteContestCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<CommonResponse<Unit>> Handle(DeleteContestCommnad request, CancellationToken cancellationToken)
        {
            var contest = await _context.Contests.FindAsync(request.Id);
            if (contest == null) return null;

            _context.Contests.Remove(contest);

            if (await _context.SaveChangesAsync(cancellationToken) == 0) return CommonResponse<Unit>.Failure("Error while saving changes");

            return CommonResponse<Unit>.Success(Unit.Value);

        }
    }
}

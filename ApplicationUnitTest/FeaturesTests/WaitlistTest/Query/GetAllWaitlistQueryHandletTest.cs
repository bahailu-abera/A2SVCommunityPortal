using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Waitlists.Dtos;
using Application.Features.Waitlists.Queries;
using Application.UnitTest.Mocks;
using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.WaitlistTest.Query
{
    public class GetAllWaitlistQueryHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockRepo;
        private readonly GetAllWaitlistQueryHandler _handler;

        public GetAllWaitlistQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();

            _handler = new GetAllWaitlistQueryHandler(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAllWaitlist()
        {
            var result = await _handler.Handle(new GetAllWaitlistQuery(), CancellationToken.None);

            result.ShouldBeOfType<CommonResponse<List<WaitlistDto>>>();
        }
    }
}

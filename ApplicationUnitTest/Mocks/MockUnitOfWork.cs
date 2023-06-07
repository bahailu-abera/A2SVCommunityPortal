using Application.Contracts.Persistence;
using Moq;

namespace Application.UnitTest.Mocks
{
    public static class MockUnitOfWork
    {
        public static Mock<IUnitOfWork> GetUnitOfWork()
        {
            var mockUow = new Mock<IUnitOfWork>();
            var mockContestRepo = MockContestRepository.GetTaskRepository();

            mockUow.Setup(r => r.ContestsRepo).Returns(mockContestRepo.Object);

            mockUow.Setup(r => r.SaveAsync()).ReturnsAsync(1);

            return mockUow;

        }


    }
}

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

            var mockApplicationRepo = MockApplicationRepository.GetApplicationRepository();

            mockUow.Setup(r => r.ApplicationRepo).Returns(mockApplicationRepo.Object);

            var mockWaitlistRepo = MockWaitlistRepository.GetWaitlistRepository();

            mockUow.Setup(r => r.WaitlistRepo).Returns(mockWaitlistRepo.Object);

            mockUow.Setup(r => r.SaveAsync()).ReturnsAsync(1);

            return mockUow;

        }


    }
}

using Application.Contracts.Persistence;
using ApplicationUnitTest.Mocks;
using Moq;

namespace Application.UnitTest.Mocks
{
    public static class MockUnitOfWork
    {
        public static Mock<IUnitOfWork> GetUnitOfWork()
        {
            var mockUow = new Mock<IUnitOfWork>();
            var mockContestRepo = MockContestRepository.GetTaskRepository();
            var mockNotificationRepo = MockNotificationRepository.GetTaskRepository();
            var mockGroupRepo = MockGroupRepository.GetTaskRepository();
            /*
            var mockSubmissionRepo = MockSubmissionRepository.GetSubmissionRepository();
            */
            var mockStepRepo = MockStepRepository.GetTaskRepository();

            mockUow.Setup(r => r.ContestsRepo).Returns(mockContestRepo.Object);
            mockUow.Setup(r => r.NotificationRepo).Returns(mockNotificationRepo.Object);
            mockUow.Setup(r => r.GroupRepo).Returns(mockGroupRepo.Object);
            /*
            mockUow.Setup(r => r.SubmissionRepo).Returns(mockSubmissionRepo.Object);
            */
            mockUow.Setup(r => r.StepRepo).Returns(mockStepRepo.Object);

            var mockApplicationRepo = MockApplicationRepository.GetApplicationRepository();

            mockUow.Setup(r => r.ApplicationRepo).Returns(mockApplicationRepo.Object);

            var mockWaitlistRepo = MockWaitlistRepository.GetWaitlistRepository();

            mockUow.Setup(r => r.WaitlistRepo).Returns(mockWaitlistRepo.Object);
            var mockQuestionRepo = MockQuestionRepository.GetQuestionRepository();
            var mockStandingRepo = MockStandingRepository.GetStandingRepository();


            mockUow.Setup(r => r.ContestsRepo).Returns(mockContestRepo.Object);
            mockUow.Setup(r => r.QuestionsRepo).Returns(mockQuestionRepo.Object);
            mockUow.Setup(r => r.StandingsRepo).Returns(mockStandingRepo.Object);

            var mockDivisionRepo = MockDivisionRepository.GetDivisionRepository();
            mockUow.Setup(r => r.DivisionsRepo).Returns(mockDivisionRepo.Object);


            mockUow.Setup(r => r.SaveAsync()).ReturnsAsync(1);

            return mockUow;

        }


    }
}

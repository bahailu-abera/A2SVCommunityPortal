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
            var mockQuestionRepo = MockQuestionRepository.GetQuestionRepository();
            var mockStandingRepo = MockStandingRepository.GetStandingRepository();
            var mockApplicationRepo = MockApplicationRepository.GetApplicationRepository();
            var mockWaitlistRepo = MockWaitlistRepository.GetWaitlistRepository();
            var mockStepRepo = MockStepRepository.GetTaskRepository();
            var mockDivisionRepo = MockDivisionRepository.GetDivisionRepository();
            var mockSubStepRepo = MockSubStepRepository.GetTaskRepository();
            var mockAnnouncementRepo = MockAnnouncementRepository.GetAnnouncementRepository();
            var mockSubmissionRepo = MockSubmissionRepository.GetSubmissionRepository();
            var userManager = MockUserManager.GetUserManager();

            mockUow.Setup(r => r.ContestsRepo).Returns(mockContestRepo.Object);

            mockUow.Setup(r => r.UserManager).Returns(userManager);

            mockUow.Setup(r => r.ContestsRepo).Returns(mockContestRepo.Object);

            mockUow.Setup(r => r.NotificationRepo).Returns(mockNotificationRepo.Object);

            mockUow.Setup(r => r.GroupRepo).Returns(mockGroupRepo.Object);

            mockUow.Setup(r => r.SubmissionRepo).Returns(mockSubmissionRepo.Object);

            mockUow.Setup(r => r.StepRepo).Returns(mockStepRepo.Object);

            mockUow.Setup(r => r.NotificationRepo).Returns(mockNotificationRepo.Object);

            mockUow.Setup(r => r.GroupRepo).Returns(mockGroupRepo.Object);

            mockUow.Setup(r => r.StepRepo).Returns(mockStepRepo.Object);

            mockUow.Setup(r => r.ApplicationRepo).Returns(mockApplicationRepo.Object);

            mockUow.Setup(r => r.WaitlistRepo).Returns(mockWaitlistRepo.Object);

            mockUow.Setup(r => r.ContestsRepo).Returns(mockContestRepo.Object);

            mockUow.Setup(r => r.QuestionsRepo).Returns(mockQuestionRepo.Object);

            mockUow.Setup(r => r.StandingsRepo).Returns(mockStandingRepo.Object);

            mockUow.Setup(r => r.DivisionsRepo).Returns(mockDivisionRepo.Object);

            mockUow.Setup(r => r.SubStepRepo).Returns(mockSubStepRepo.Object);

            mockUow.Setup(r => r.AnnouncementRepo).Returns(mockAnnouncementRepo.Object);

            mockUow.Setup(r => r.SaveAsync()).ReturnsAsync(1);

            return mockUow;
        }

    }
}

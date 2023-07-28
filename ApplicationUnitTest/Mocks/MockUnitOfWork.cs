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

            mockUow.Setup(r => r.ContestsRepository).Returns(mockContestRepo.Object);

            mockUow.Setup(r => r.UserManager).Returns(userManager);

            mockUow.Setup(r => r.NotificationRepository).Returns(mockNotificationRepo.Object);

            mockUow.Setup(r => r.GroupRepository).Returns(mockGroupRepo.Object);

            mockUow.Setup(r => r.SubmissionRepository).Returns(mockSubmissionRepo.Object);

            mockUow.Setup(r => r.StepRepository).Returns(mockStepRepo.Object);

            mockUow.Setup(r => r.StepRepository).Returns(mockStepRepo.Object);

            mockUow.Setup(r => r.ApplicationRepository).Returns(mockApplicationRepo.Object);

            mockUow.Setup(r => r.WaitlistRepository).Returns(mockWaitlistRepo.Object);

            mockUow.Setup(r => r.QuestionsRepository).Returns(mockQuestionRepo.Object);

            mockUow.Setup(r => r.StandingsRepository).Returns(mockStandingRepo.Object);

            mockUow.Setup(r => r.DivisionsRepository).Returns(mockDivisionRepo.Object);

            mockUow.Setup(r => r.SubStepRepository).Returns(mockSubStepRepo.Object);

            mockUow.Setup(r => r.AnnouncementRepository).Returns(mockAnnouncementRepo.Object);

            mockUow.Setup(r => r.SaveAsync()).ReturnsAsync(1);

            return mockUow;
        }
    }
}

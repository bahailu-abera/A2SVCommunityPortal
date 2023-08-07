using Application.Contracts.Persistence;
using Domain.Entities;
using Moq;

namespace Application.UnitTest.Mocks
{
    public static class MockApplicationRepository
    {
        public static Mock<IApplicationRepository> GetApplicationRepository()
        {
            var applications = new List<ApplicationEntity>
            {
                new ApplicationEntity { Id = 1, Status = Domain.Common.ApplicationStatus.Pending },
                new ApplicationEntity { Id = 2, Status = Domain.Common.ApplicationStatus.Pending }
            };

            var mockRepo = new Mock<IApplicationRepository>();

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(applications);

            mockRepo
                .Setup(r => r.AddAsync(It.IsAny<ApplicationEntity>()))
                .ReturnsAsync(
                    (ApplicationEntity application) =>
                    {
                        application.Id = applications.Count() + 1;
                        applications.Add(application);
                        return application;
                    }
                );

            mockRepo
                .Setup(r => r.UpdateAsync(It.IsAny<ApplicationEntity>()))
                .Callback(
                    (ApplicationEntity application) =>
                    {
                        var newapplications = applications.Where((r) => r.Id != application.Id);
                        applications = newapplications.ToList();
                        applications.Add(application);
                    }
                );

            mockRepo
                .Setup(r => r.DeleteAsync(It.IsAny<ApplicationEntity>()))
                .Callback(
                    (ApplicationEntity application) =>
                    {
                        applications.Remove(application);
                    }
                );

            mockRepo
                .Setup(r => r.Exists(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        var application = applications.FirstOrDefault((r) => r.Id == Id);
                        return application != null;
                    }
                );

            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        return applications.FirstOrDefault((r) => r.Id == Id);
                    }
                );

            return mockRepo;
        }
    }
}

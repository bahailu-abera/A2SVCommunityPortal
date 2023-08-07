using Application.Contracts.Persistence;
using Domain.Entities;
using Moq;

namespace Application.UnitTest.Mocks
{
    public static class MockWaitlistRepository
    {
        public static Mock<IWaitlistRepository> GetWaitlistRepository()
        {
            var waitlists = new List<Waitlist>
            {
                new Waitlist { Id = 1, },
                new Waitlist { Id = 2, }
            };

            var mockRepo = new Mock<IWaitlistRepository>();

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(waitlists);

            mockRepo
                .Setup(r => r.AddAsync(It.IsAny<Waitlist>()))
                .ReturnsAsync(
                    (Waitlist waitlist) =>
                    {
                        waitlist.Id = waitlists.Count() + 1;
                        waitlists.Add(waitlist);
                        return waitlist;
                    }
                );

            mockRepo
                .Setup(r => r.UpdateAsync(It.IsAny<Waitlist>()))
                .Callback(
                    (Waitlist waitlist) =>
                    {
                        var newwaitlists = waitlists.Where((r) => r.Id != waitlist.Id);
                        waitlists = newwaitlists.ToList();
                        waitlists.Add(waitlist);
                    }
                );

            mockRepo
                .Setup(r => r.DeleteAsync(It.IsAny<Waitlist>()))
                .Callback(
                    (Waitlist waitlist) =>
                    {
                        waitlists.Remove(waitlist);
                    }
                );

            mockRepo
                .Setup(r => r.Exists(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        var waitlist = waitlists.FirstOrDefault((r) => r.Id == Id);
                        return waitlist != null;
                    }
                );

            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        return waitlists.FirstOrDefault((r) => r.Id == Id);
                    }
                );

            return mockRepo;
        }
    }
}

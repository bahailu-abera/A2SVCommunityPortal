using System.Collections;
using System.Globalization;
using Application.Contracts.Persistence;
using Domain;
using Moq;

namespace Application.UnitTest.Mocks
{
    public static class MockContestRepository
    {
        public static Mock<IContestRepository> GetTaskRepository()
        {
            var Contests = new List<Contest>
            {
                 new Contest
                {
                    Id = 1,
                    Title = "Title",
                    Date = DateTime.ParseExact("20/02/2023 00:00", "dd/MM/yyyy hh:mm", CultureInfo.InvariantCulture),
                    Link = "contestlink",
                    Description = "description",
                 },

                new Contest
                {
                    Id = 2,
                    Title = "Title",
                    Date = DateTime.ParseExact("20/02/2023 00:00", "dd/MM/yyyy hh:mm", CultureInfo.InvariantCulture),
                    Link = "contestlink",
                    Description = "description",
                 }
            };

            var mockRepo = new Mock<IContestRepository>();

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(Contests);
            mockRepo.Setup(r => r.GetAllSortedByTime()).ReturnsAsync(() =>
            {
                Contests.Sort((a, b) => a.Date.CompareTo(b.Date));
                return Contests;
            });

            mockRepo.Setup(r => r.AddAsync(It.IsAny<Contest>())).ReturnsAsync((Contest task) =>
            {
                task.Id = Contests.Count() + 1;
                Contests.Add(task);
                return task;
            });

            mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Contest>())).Callback((Contest task) =>
            {
                var newTasks = Contests.Where((r) => r.Id != task.Id);
                Contests = newTasks.ToList();
                Contests.Add(task);
            });

            mockRepo.Setup(r => r.DeleteAsync(It.IsAny<Contest>())).Callback((Contest task) =>
            {
                Contests.Remove(task);
            });

            mockRepo.Setup(r => r.Exists(It.IsAny<long>())).ReturnsAsync((long Id) =>
            {
                var Task = Contests.FirstOrDefault((r) => r.Id == Id);
                return Task != null;
            });



            mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<long>())).ReturnsAsync((long Id) =>
            {
                return Contests.FirstOrDefault((r) => r.Id == Id);
            });

            mockRepo.Setup(r => r.GetContestWithStandings(It.IsAny<long>())).ReturnsAsync((long Id) =>
            {
                var contest = Contests.FirstOrDefault((r) => r.Id == Id);
                if (contest != null) contest.Standings = new List<Standing>();

                return contest;
            });

            return mockRepo;

        }
    }
}

using System.Globalization;

using Application.Contracts.Persistence;
using Domain.Entities;
using Moq;

namespace Application.UnitTest.Mocks
{
    public static class MockContestRepository
    {
        public static Mock<IContestRepository> GetTaskRepository()
        {
            var contests = new List<Contest>
            {
                new Contest
                {
                    Id = 1,
                    Title = "Title",
                    Date = DateTime.ParseExact(
                        "20/02/2023 00:00",
                        "dd/MM/yyyy hh:mm",
                        CultureInfo.InvariantCulture
                    ),
                    Link = "contestlink",
                    Description = "description",
                },
                new Contest
                {
                    Id = 2,
                    Title = "Title",
                    Date = DateTime.ParseExact(
                        "20/02/2023 00:00",
                        "dd/MM/yyyy hh:mm",
                        CultureInfo.InvariantCulture
                    ),
                    Link = "contestlink",
                    Description = "description",
                },
            };

            var mockRepo = new Mock<IContestRepository>();

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(contests);

            mockRepo
                .Setup(r => r.GetAllSortedByTimeAsync())
                .ReturnsAsync(() =>
                {
                    contests.Sort((a, b) => a.Date.CompareTo(b.Date));

                    return contests;
                });

            mockRepo
                .Setup(r => r.AddAsync(It.IsAny<Contest>()))
                .ReturnsAsync(
                    (Contest task) =>
                    {
                        task.Id = contests.Count + 1;
                        contests.Add(task);
                        return task;
                    }
                );

            mockRepo
                .Setup(r => r.UpdateAsync(It.IsAny<Contest>()))
                .Callback(
                    (Contest task) =>
                    {
                        var newTasks = contests.Where((r) => r.Id != task.Id);
                        contests = newTasks.ToList();
                        contests.Add(task);
                    }
                );

            mockRepo
                .Setup(r => r.DeleteAsync(It.IsAny<Contest>()))
                .Callback(
                    (Contest task) =>
                    {
                        contests.Remove(task);
                    }
                );

            mockRepo
                .Setup(r => r.Exists(It.IsAny<long>()))
                .ReturnsAsync(
                    (long id1) =>
                    {
                        var task1 = contests.First((r) => r.Id == id1);

                        return task1 != null;
                    }
                );

            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long id1) =>
                    {
                        return contests.First((r) => r.Id == id1);
                    }
                );

            mockRepo
                .Setup(r => r.GetContestWithStandingAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long id) =>
                    {
                        var contest = contests.FirstOrDefault((r) => r.Id == id);

                        if (contest != null)
                        {
                            contest.Standings = new List<Standing>();
                        }

                        return contest;
                    }
                );

            return mockRepo;
        }
    }
}

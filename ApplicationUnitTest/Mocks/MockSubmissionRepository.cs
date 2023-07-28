using System.Globalization;

using Application.Contracts.Persistence;

using Domain;
using Domain.Common;

using Moq;

namespace ApplicationUnitTest.Mocks
{
    public static class MockSubmissionRepository
    {
        public static Mock<ISubmissionRepository> GetSubmissionRepository()
        {
            var Submissions = new List<Submission>
            {
                new Submission
                {
                    Id = 1,
                    ContestId = 1,
                    UserId = "userid",
                    QuestionId = 1,
                    Verdict = VerdictStatus.Accepted,
                    When = DateTime.ParseExact(
                        "20/02/2023 00:00",
                        "dd/MM/yyyy hh:mm",
                        CultureInfo.InvariantCulture
                    ),
                    Link = "Submission link",
                },
                new Submission
                {
                    Id = 2,
                    ContestId = 2,
                    UserId = "userid",
                    QuestionId = 2,
                    Verdict = VerdictStatus.Accepted,
                    When = DateTime.ParseExact(
                        "20/02/2023 00:00",
                        "dd/MM/yyyy hh:mm",
                        CultureInfo.InvariantCulture
                    ),
                    Link = "Submission link",
                }
            };

            var mockRepo = new Mock<ISubmissionRepository>();

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(Submissions);
            mockRepo.Setup(r => r.GetAllPopulatedAsync()).ReturnsAsync(Submissions);

            mockRepo
                .Setup(r => r.AddAsync(It.IsAny<Submission>()))
                .ReturnsAsync(
                    (Submission submission) =>
                    {
                        submission.Id = Submissions.Count + 1;
                        Submissions.Add(submission);
                        return submission;
                    }
                );

            mockRepo
                .Setup(r => r.UpdateAsync(It.IsAny<Submission>()))
                .Callback(
                    (Submission submission) =>
                    {
                        var newSubmissions = Submissions.Where((r) => r.Id != submission.Id);
                        Submissions = newSubmissions.ToList();
                        Submissions.Add(submission);
                    }
                );

            mockRepo
                .Setup(r => r.DeleteAsync(It.IsAny<Submission>()))
                .Callback(
                    (Submission submission) =>
                    {
                        Submissions.Remove(submission);
                    }
                );

            mockRepo
                .Setup(r => r.Exists(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        var submission = Submissions.FirstOrDefault((r) => r.Id == Id);
                        return submission != null;
                    }
                );

            mockRepo
                .Setup(r => r.GetByIdPopulatedAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        var submission = Submissions.FirstOrDefault((r) => r.Id == Id);
                        return submission;
                    }
                );

            mockRepo
                .Setup(r => r.GetByContestId(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        return new List<Submission>();
                    }
                );

            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        return Submissions.FirstOrDefault((r) => r.Id == Id);
                    }
                );

            return mockRepo;
        }
    }
}

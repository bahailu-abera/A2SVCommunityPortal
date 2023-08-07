using Application.Contracts.Persistence;
using Domain.Entities;
using Moq;

namespace Application.UnitTest.Mocks
{
    public static class MockDivisionRepository
    {
        public static Mock<IDivisionRepository> GetDivisionRepository()
        {
            var divisions = new List<Division>
            {
                new Division
                {
                    Id = 1,
                    Level = 2,
                    Groups = new List<Group>()
                },
                new Division
                {
                    Id = 2,
                    Level = 2,
                    Groups = new List<Group>()
                },
            };

            var mockRepo = new Mock<IDivisionRepository>();

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(divisions);

            mockRepo
                .Setup(r => r.AddAsync(It.IsAny<Division>()))
                .ReturnsAsync(
                    (Division division) =>
                    {
                        division.Id = divisions.Count + 1;
                        divisions.Add(division);
                        return division;
                    }
                );

            mockRepo
                .Setup(r => r.UpdateAsync(It.IsAny<Division>()))
                .Callback(
                    (Division division) =>
                    {
                        var newdivisions = divisions.Where((r) => r.Id != division.Id);
                        divisions = newdivisions.ToList();
                        divisions.Add(division);
                    }
                );

            mockRepo
                .Setup(r => r.DeleteAsync(It.IsAny<Division>()))
                .Callback(
                    (Division division) =>
                    {
                        divisions.Remove(division);
                    }
                );

            mockRepo
                .Setup(r => r.Exists(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        var division = divisions.FirstOrDefault((r) => r.Id == Id);
                        return division != null;
                    }
                );

            mockRepo
                .Setup(r => r.GetByIdAsync(It.IsAny<long>()))
                .ReturnsAsync(
                    (long Id) =>
                    {
                        return divisions.FirstOrDefault((r) => r.Id == Id);
                    }
                );

            return mockRepo;
        }
    }
}

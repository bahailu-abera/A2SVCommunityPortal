using System.Globalization;

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Commands;
using Application.Features.Contests.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.ContestTest.Command
{
    public class CreateContestCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly CreateContestDto _contestDto;
        private readonly CreateContestCommandHandler _handler;

        public CreateContestCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _contestDto = new CreateContestDto
            {
                Title = "Title",
                Date = DateTime.ParseExact(
                    "20/02/2023 00:00",
                    "dd/MM/yyyy hh:mm",
                    CultureInfo.InvariantCulture
                ),
                Link = "contestlink",
                GymId = 1,
                Description = "description",
            };

            _handler = new CreateContestCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task CreateContest()
        {
            var result = await _handler.Handle(
                new CreateContestCommand() { Contest = _contestDto },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<long>>();

            var contests = await _mockUnitOfWork.Object.ContestsRepository.GetAllAsync();

            contests.Count().ShouldBe(3);
        }

        [Fact]
        public async Task InvalidContestAdded()
        {
            _contestDto.Link = null;

            await _handler.Handle(
                new CreateContestCommand() { Contest = _contestDto },
                CancellationToken.None
            );

            var tasks = await _mockUnitOfWork.Object.ContestsRepository.GetAllAsync();

            tasks.Count().ShouldBe(2);
        }
    }
}

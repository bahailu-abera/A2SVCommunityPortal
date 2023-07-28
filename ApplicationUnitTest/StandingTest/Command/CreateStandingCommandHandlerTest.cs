using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Standings.Command;
using Application.Features.Standings.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.StandingTest.Command
{
    public class CreateStandingCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly CreateStandingDto _standingDto;
        private readonly CreateStandingCommandHandler _handler;

        public CreateStandingCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _standingDto = new CreateStandingDto
            {
                Rank = 3,
                QuestionsSolved = 3,
                ContestId = 3,
                UserId = "3"
            };

            _handler = new CreateStandingCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        // [Fact]

        // public async Task CreateStanding()
        // {
        //     var result = await _handler.Handle(new CreateStandingCommand{ Standing = _standingDto }, CancellationToken.None);
        //     // result.ShouldBeOfType<CommonResponse<long>>();
        //     // result.IsSuccess.ShouldBeTrue();
        //     // var standings = await _mockUnitOfWork.Object.StandingsRepository.GetAllAsync();
        //     // standings.Count().ShouldBe(3);
        // }

        [Fact]
        public async Task InvalidStanding_Added()
        {
            var result = await _handler.Handle(
                new CreateStandingCommand() { Standing = new CreateStandingDto() },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();

            var standings = await _mockUnitOfWork.Object.StandingsRepository.GetAllAsync();
            standings.Count().ShouldBe(2);
        }
    }
}

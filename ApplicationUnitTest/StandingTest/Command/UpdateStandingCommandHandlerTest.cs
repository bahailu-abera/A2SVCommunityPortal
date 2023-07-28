using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Standings.Command;
using Application.Features.Standings.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.StandingTest.Command
{
    public class UpdateStandingCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly UpdateStandingDto _standingDto;
        private readonly UpdateStandingCommandHandler _handler;

        public UpdateStandingCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _standingDto = new UpdateStandingDto
            {
                Id = 1,
                Rank = 1,
                QuestionsSolved = 2
            };

            _handler = new UpdateStandingCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task UpdateStanding()
        {
            var result = await _handler.Handle(
                new UpdateStandingCommand() { Standing = _standingDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var standings = await _mockUnitOfWork.Object.StandingsRepository.GetByIdAsync(
                _standingDto.Id
            );
        }

        [Fact]
        public async Task Update_Standing_Doesnt_Exist()
        {
            _standingDto.Id = 0;
            var result = await _handler.Handle(
                new UpdateStandingCommand() { Standing = _standingDto },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var standings = await _mockUnitOfWork.Object.StandingsRepository.GetAllAsync();
            standings.Count().ShouldBe(2);
        }
    }
}

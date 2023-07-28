using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Standings.Command;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.StandingTest.Command
{
    public class DeleteStandingCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private long _id { get; set; }
        private readonly DeleteStandingCommandHandler _handler;

        public DeleteStandingCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 2;

            _handler = new DeleteStandingCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task DeleteStanding()
        {
            var result = await _handler.Handle(
                new DeleteStandingCommand() { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var standings = await _mockUnitOfWork.Object.StandingsRepository.GetAllAsync();
            standings.Count().ShouldBe(1);
        }

        [Fact]
        public async Task Delete_Standing_Doesnt_Exist()
        {
            _id = 0;
            var result = await _handler.Handle(
                new DeleteStandingCommand() { Id = _id },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var standings = await _mockUnitOfWork.Object.StandingsRepository.GetAllAsync();
            standings.Count().ShouldBe(2);
        }
    }
}

using System.Globalization;
using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Contests.Command;
using Application.Features.Contests.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using MediatR;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.Contesttest.Command
{
    public class UpdateContestCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly UpdateContestDto _contestDto;
        private readonly UpdateContestCommandHandler _handler;
        public UpdateContestCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _contestDto = new UpdateContestDto
            {
                Id = 1,
                Title = "NewTitle",
                Date = DateTime.ParseExact("20/02/2024 00:00", "dd/MM/yyyy hh:mm", CultureInfo.InvariantCulture),
                Link = "Newcontestlink",
                Description = "Newdescription",
            };

            _handler = new UpdateContestCommandHandler(_mockUnitOfWork.Object, _mapper);

        }


        [Fact]
        public async Task UpdateContest()
        {
            var result = await _handler.Handle(new UpdateContestCommand() { Contest = _contestDto }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var Task = await _mockUnitOfWork.Object.ContestsRepo.GetByIdAsync(_contestDto.Id);
        }

        [Fact]
        public async Task Update_With_Invalid_TaskNO()
        {
            _contestDto.Id = -1;
            await _handler.Handle(new UpdateContestCommand() { Contest = _contestDto }, CancellationToken.None);


        }


    }
}




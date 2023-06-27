using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntity.Command;
using Application.Features.ApplicationEntity.Dto;
using Application.Features.Divisions.Command;
using Application.Features.Divisions.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using MediatR;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.DivisionTest.Command
{
    public class UpdateDivisionCommandHandletTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly UpdateDivisionDto _divisionDto;
        private readonly UpdateDivisionCommandHandler _handler;
        public UpdateDivisionCommandHandletTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _divisionDto = new UpdateDivisionDto
            {
                Id = 2,
                Level = 3

            };

            _handler = new UpdateDivisionCommandHandler(_mockUnitOfWork.Object, _mapper);

        }


        [Fact]
        public async Task UpdateApplication()
        {
            var result = await _handler.Handle(new UpdateDivisionCommand() { Division = _divisionDto }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var division = await _mockUnitOfWork.Object.DivisionsRepo.GetByIdAsync(_divisionDto.Id);
        }

        [Fact]
        public async Task Update_With_Invalid_TaskNO()
        {
            _divisionDto.Id = -1;
            await _handler.Handle(new UpdateDivisionCommand() { Division = _divisionDto }, CancellationToken.None);


        }


    }
}

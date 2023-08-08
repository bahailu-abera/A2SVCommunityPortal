using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Divisions.Commands;
using Application.Features.Divisions.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.DivisionTest.Command
{
    public class CreateDivisionCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;

        private readonly CreateDivisionDto _divisionDto;
        private readonly CreateDivisionCommandHandler _handler;

        public CreateDivisionCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _divisionDto = new CreateDivisionDto { Level = 2, };

            _handler = new CreateDivisionCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task CreateApplication()
        {
            var result = await _handler.Handle(
                new CreateDivisionCommand() { Division = _divisionDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();

            var divisions = await _mockUnitOfWork.Object.DivisionsRepository.GetAllAsync();
            divisions.Count().ShouldBe(3);
        }

        [Fact]
        public async Task InvalidApplication_Added()
        {
            _divisionDto.Level = 0;
            var result = await _handler.Handle(
                new CreateDivisionCommand() { Division = _divisionDto },
                CancellationToken.None
            );

            result.Message.ShouldBe("Validation failed");
            result.ShouldBeOfType<CommonResponse<long>>();
            result.IsSuccess.ShouldBeFalse();

            var divisions = await _mockUnitOfWork.Object.ApplicationRepository.GetAllAsync();
            divisions.Count().ShouldBe(2); // The Tasks should not be created
        }
    }
}

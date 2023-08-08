using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntities.Commands;
using Application.Features.ApplicationEntities.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using MediatR;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.ApplicationTest.Command
{
    public class UpdateApplicationCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly UpdateApplicationDto _applicationDto;
        private readonly UpdateApplicationCommandHandler _handler;

        public UpdateApplicationCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _applicationDto = new UpdateApplicationDto
            {
                Id = 2,
                Status = "Approved"
                // Status = Domain.Common.ApplicationStatus.Approved
            };

            _handler = new UpdateApplicationCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task UpdateApplication()
        {
            var result = await _handler.Handle(
                new UpdateApplicationCommand() { Application = _applicationDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var task = await _mockUnitOfWork.Object.ApplicationRepository.GetByIdAsync(
                _applicationDto.Id
            );
        }

        [Fact]
        public async Task Update_With_Invalid_TaskNO()
        {
            _applicationDto.Id = -1;
            await _handler.Handle(
                new UpdateApplicationCommand() { Application = _applicationDto },
                CancellationToken.None
            );
        }
    }
}

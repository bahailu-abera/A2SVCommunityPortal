using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntities.Commands;
using Application.Features.ApplicationEntities.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.ApplicationTest.Command
{
    public class CreateApplicationCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;

        private readonly CreateApplicationDto _applicationDto;
        private readonly CreateApplicationCommandHandler _handler;

        public CreateApplicationCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _applicationDto = new CreateApplicationDto
            {
                Status = "Pending"
                // Status = Domain.Common.ApplicationStatus.Pending
            };

            _handler = new CreateApplicationCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task CreateApplication()
        {
            var result = await _handler.Handle(
                new CreateApplicationCommand() { Application = _applicationDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();

            var applications = await _mockUnitOfWork.Object.ApplicationRepository.GetAllAsync();
            applications.Count().ShouldBe(3);
        }

        [Fact]
        public async Task InvalidApplication_Added()
        {
            _applicationDto.Status = "not selected";
            // _applicationDto.Status = Domain.Common.ApplicationStatus.Approved;
            var result = await _handler.Handle(
                new CreateApplicationCommand() { Application = _applicationDto },
                CancellationToken.None
            );

            result.Message.ShouldBe("Validation failed");
            result.ShouldBeOfType<CommonResponse<long>>();
            result.IsSuccess.ShouldBeFalse();

            var applications = await _mockUnitOfWork.Object.ApplicationRepository.GetAllAsync();
            applications.Count().ShouldBe(2); // The Tasks should not be created
        }
    }
}

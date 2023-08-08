using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Waitlists.Commands;
using Application.Features.Waitlists.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.WaitlistTest.Command
{
    public class UpdateWaitlistCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly UpdateWaitlistDto _waitlistDto;
        private readonly UpdateWaitlistCommandHandler _handler;

        public UpdateWaitlistCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _waitlistDto = new UpdateWaitlistDto
            {
                Id = 2,
                // Status = "Approved"
                // Status = Domain.Common.WaitlistStatus.Approved
            };

            _handler = new UpdateWaitlistCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task UpdateWaitlist()
        {
            var result = await _handler.Handle(
                new UpdateWaitlistCommand() { Waitlist = _waitlistDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var waitlist = await _mockUnitOfWork.Object.WaitlistRepository.GetByIdAsync(
                _waitlistDto.Id
            );
        }

        [Fact]
        public async Task Update_With_Invalid_TaskNO()
        {
            _waitlistDto.Id = -1;
            await _handler.Handle(
                new UpdateWaitlistCommand() { Waitlist = _waitlistDto },
                CancellationToken.None
            );
        }
    }
}

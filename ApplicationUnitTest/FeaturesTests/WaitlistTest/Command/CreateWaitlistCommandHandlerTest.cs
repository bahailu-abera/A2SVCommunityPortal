using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Waitlists.Commands;
using Application.Features.Waitlists.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.WaitlistTest.Command
{
    public class CreateWaitlistCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;

        private readonly CreateWaitlistDto _waitlistDto;
        private readonly CreateWaitlistCommandHandler _handler;

        public CreateWaitlistCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _waitlistDto = new CreateWaitlistDto { };

            _handler = new CreateWaitlistCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task CreateWaitlist()
        {
            var result = await _handler.Handle(
                new CreateWaitlistCommand() { Waitlist = _waitlistDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();

            var waitlists = await _mockUnitOfWork.Object.WaitlistRepository.GetAllAsync();
            waitlists.Count().ShouldBe(3);
        }

        [Fact]
        public async Task InvalidWaitlist_Added()
        {
            // _waitlistDto.Id =-2;
            // _WaitlistDto.Status = Domain.Common.WaitlistStatus.Approved;
            var result = await _handler.Handle(
                new CreateWaitlistCommand() { Waitlist = _waitlistDto },
                CancellationToken.None
            );

            result.Message.ShouldBe(null);
            result.ShouldBeOfType<CommonResponse<long>>();
            result.IsSuccess.ShouldBeTrue();

            var waitlists = await _mockUnitOfWork.Object.WaitlistRepository.GetAllAsync();
            waitlists.Count().ShouldBe(3); // The Tasks should not be created
        }
    }
}

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Waitlists.Command;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.WaitlistTest.Command
{
    public class DeleteWaitlistCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id { get; set; }
        private readonly DeleteWaitlistCommandHandler _handler;

        public DeleteWaitlistCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 2;

            _handler = new DeleteWaitlistCommandHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task DeleteWaitlist()
        {
            var result = await _handler.Handle(
                new DeleteWaitlistCommand() { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var waitlists = await _mockRepo.Object.WaitlistRepository.GetAllAsync();

            waitlists.Count().ShouldBe(1);
        }

        [Fact]
        public async Task Delete_Waitlist_Doesnt_Exist()
        {
            _id = 0;
            var result = await _handler.Handle(
                new DeleteWaitlistCommand() { Id = _id },
                CancellationToken.None
            );
            result.ShouldBe(null);

            var waitlists = await _mockRepo.Object.WaitlistRepository.GetAllAsync();
            waitlists.Count().ShouldBe(2);
        }
    }
}

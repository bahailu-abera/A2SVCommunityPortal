using AutoMapper;
using MediatR;
using Moq;
using Shouldly;
using Application.UnitTest.Mocks;
using Application.Profiles;
using Application.Contracts.Persistence;
using Application.Features.Contests.Command;
using Application.Common;

namespace ApplicationUnitTest.ContestTest.Command
{
    public class DeleteContestCommandHandlerTest
    {

        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id { get; set; }
        private readonly DeleteContestCommandHandler _handler;
        public DeleteContestCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 2;

            _handler = new DeleteContestCommandHandler(_mockRepo.Object, _mapper);

        }


        [Fact]
        public async Task DeleteContest()
        {

            var result = await _handler.Handle(new DeleteContestCommand() { Id = _id }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var Contests = await _mockRepo.Object.ContestsRepo.GetAllAsync();

            Contests.Count().ShouldBe(1);
        }

        [Fact]
        public async Task Delete_Contest_Doesnt_Exist()
        {

            _id = 0;
            var result = await _handler.Handle(new DeleteContestCommand() { Id = _id }, CancellationToken.None);
            result.ShouldBe(null);

            var Contests = await _mockRepo.Object.ContestsRepo.GetAllAsync();
            Contests.Count().ShouldBe(2);

        }
    }
}




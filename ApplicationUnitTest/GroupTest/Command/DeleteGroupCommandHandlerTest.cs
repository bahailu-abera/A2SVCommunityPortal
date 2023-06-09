using AutoMapper;
using MediatR;
using Moq;
using Shouldly;
using Application.UnitTest.Mocks;
using Application.Profiles;
using Application.Contracts.Persistence;
using Application.Features.Groups.Command;
using Application.Common;

namespace ApplicationUnitTest.GroupTest.Command
{
    public class DeleteGroupCommandHandlerTest
    {

        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id { get; set; }
        private readonly DeleteGroupCommandHandler _handler;
        public DeleteGroupCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 2;

            _handler = new DeleteGroupCommandHandler(_mockRepo.Object, _mapper);

        }


        [Fact]
        public async Task DeleteGroup()
        {

            var result = await _handler.Handle(new DeleteGroupCommand() { Id = _id }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var Groups = await _mockRepo.Object.GroupRepo.GetAllAsync();

            Groups.Count().ShouldBe(1);
        }

        [Fact]
        public async Task Delete_Group_Doesnt_Exist()
        {

            _id = 0;
            var result = await _handler.Handle(new DeleteGroupCommand() { Id = _id }, CancellationToken.None);
            result.ShouldBe(null);

            var Groups = await _mockRepo.Object.GroupRepo.GetAllAsync();
            Groups.Count().ShouldBe(2);

        }
    }
}




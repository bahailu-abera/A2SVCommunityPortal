using AutoMapper;
using MediatR;
using Moq;
using Shouldly;
using Application.UnitTest.Mocks;
using Application.Profiles;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntity.Command;
using Application.Common;

namespace ApplicationUnitTest.ApplicationTest.Command
{
    public class DeleteApplicationCommandHandlerTest
    {

        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id { get; set; }
        private readonly DeleteApplicationCommandHandler _handler;
        public DeleteApplicationCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 2;

            _handler = new DeleteApplicationCommandHandler(_mockRepo.Object, _mapper);

        }


        [Fact]
        public async Task DeleteApplication()
        {

            var result = await _handler.Handle(new DeleteApplicationCommand() { Id = _id }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var applications = await _mockRepo.Object.ApplicationRepo.GetAllAsync();

            applications.Count().ShouldBe(1);
        }

        [Fact]
        public async Task Delete_Application_Doesnt_Exist()
        {

            _id = 0;
            var result = await _handler.Handle(new DeleteApplicationCommand() { Id = _id }, CancellationToken.None);
            result.ShouldBe(null);

            var Applications = await _mockRepo.Object.ApplicationRepo.GetAllAsync();
            Applications.Count().ShouldBe(2);

        }
    }
}




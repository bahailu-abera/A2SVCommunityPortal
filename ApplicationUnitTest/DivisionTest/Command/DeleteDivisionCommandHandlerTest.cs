using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.ApplicationEntity.Command;
using Application.Features.Divisions.Command;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using MediatR;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.DivisionTest.Command
{
    public class DeleteDivisionCommandHandlerTest
    {

        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id { get; set; }
        private readonly DeleteDivisionCommandHandler _handler;
        public DeleteDivisionCommandHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 2;

            _handler = new DeleteDivisionCommandHandler(_mockRepo.Object, _mapper);

        }


        [Fact]
        public async Task DeleteDivision()
        {

            var result = await _handler.Handle(new DeleteDivisionCommand() { Id = _id }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var divisions = await _mockRepo.Object.DivisionsRepo.GetAllAsync();

            divisions.Count().ShouldBe(1);
        }

        [Fact]
        public async Task Delete_Application_Doesnt_Exist()
        {

            _id = 0;
            var result = await _handler.Handle(new DeleteDivisionCommand() { Id = _id }, CancellationToken.None);
            result.ShouldBe(null);

            var divisions = await _mockRepo.Object.DivisionsRepo.GetAllAsync();
            divisions.Count().ShouldBe(2);

        }
    }
}




using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Command;
using Application.Features.Groups.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.GroupTest.Command
{
    public class UpdateGroupCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly UpdateGroupDto _groupDto;
        private readonly UpdateGroupCommandHandler _handler;

        public UpdateGroupCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _groupDto = new UpdateGroupDto { Id = 1, Name = "group 12", };

            _handler = new UpdateGroupCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task UpdateGroup()
        {
            var result = await _handler.Handle(
                new UpdateGroupCommand() { Group = _groupDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<Unit>>();
        }
    }
}

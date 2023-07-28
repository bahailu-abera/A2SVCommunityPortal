using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Group.Command;
using Application.Features.Group.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using MediatR;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.Grouptest.Command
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

            var Task = await _mockUnitOfWork.Object.GroupRepository.GetByIdAsync(_groupDto.Id);
        }

        [Fact]
        public async Task Update_With_Invalid_TaskNO()
        {
            _groupDto.Id = -1;
            await _handler.Handle(
                new UpdateGroupCommand() { Group = _groupDto },
                CancellationToken.None
            );
        }
    }
}

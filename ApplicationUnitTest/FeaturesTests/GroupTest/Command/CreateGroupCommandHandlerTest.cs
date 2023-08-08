using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Groups.Commands;
using Application.Features.Groups.Dtos;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.GroupTest.Command
{
    public class CreateGroupCommandHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;

        private readonly CreateGroupDto _groupDto;
        private readonly CreateGroupCommandHandler _handler;

        public CreateGroupCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _groupDto = new CreateGroupDto
            {
                Name = "Group 3",
                // Members = new List<long>()
            };

            _handler = new CreateGroupCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task CreateGroup()
        {
            var result = await _handler.Handle(
                new CreateGroupCommand() { Group = _groupDto },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<long>>();

            var groups = await _mockUnitOfWork.Object.GroupRepository.GetAllAsync();
            groups.Count().ShouldBe(3);
        }

        [Fact]
        public async Task InvalidGroup_Added()
        {
            _groupDto.Name = null;
            await _handler.Handle(
                new CreateGroupCommand() { Group = _groupDto },
                CancellationToken.None
            );

            var tasks = await _mockUnitOfWork.Object.GroupRepository.GetAllAsync();

            tasks.Count().ShouldBe(2);
        }
    }
}

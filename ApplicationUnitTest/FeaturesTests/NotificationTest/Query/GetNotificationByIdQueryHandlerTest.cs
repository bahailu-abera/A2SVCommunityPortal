using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notifications.Dtos;
using Application.Features.Notifications.Queries;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.NotificationTest.Query
{
    public class GetNotificationByIdQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private long _id;
        private readonly GetNotificationByIdQueryHandler _handler;

        public GetNotificationByIdQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _id = 1;
            _handler = new GetNotificationByIdQueryHandler(_mockRepo.Object, _mapper);
        }

        [Fact]
        public async Task GetNotificationById()
        {
            var result = await _handler.Handle(
                new GetNotificationByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<NotificationDto>>();
        }

        [Fact]
        public async Task GetNonExistingNotification()
        {
            _id = 0;
            var result = await _handler.Handle(
                new GetNotificationByIdQuery { Id = _id },
                CancellationToken.None
            );
            result.ShouldBeOfType<CommonResponse<NotificationDto>>();

            result.Value.ShouldBeNull();
        }
    }
}

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notification.Dto;
using Application.Features.Notification.Query;
using Application.Features.Notifications.Dto;
using Application.Features.Notifications.Query;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.Notificationtest.Query
{
    public class GetAllNotificationQueryHandlerTest
    {
        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private readonly GetAllNotificationQueryHandler _handler;
        public GetAllNotificationQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _handler = new GetAllNotificationQueryHandler(_mockRepo.Object, _mapper);

        }


        [Fact]
        public async Task GetAllNotification()
        {
            var result = await _handler.Handle(new GetAllNotificationQuery(), CancellationToken.None);

            result.ShouldBeOfType<CommonResponse<List<NotificationDto>>>();
            result.Value.Count().ShouldBe(2);

        }
    }
}

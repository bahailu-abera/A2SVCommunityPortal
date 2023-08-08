using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Notifications.Dtos;
using Application.Features.Notifications.Queries;
using Application.Profiles;
using Application.UnitTest.Mocks;

using AutoMapper;

using Domain.Common;

using Moq;

using Shouldly;

namespace ApplicationUnitTest.FeaturesTests.NotificationTest.Query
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
            var result = await _handler.Handle(
                new GetAllNotificationQuery()
                {
                    UserId = "",
                    PageNumber = 1,
                    PageSize = 10
                },
                CancellationToken.None
            );

            result.ShouldBeOfType<CommonResponse<PaginatedList<NotificationDto>>>();

            result.ShouldBeOfType<CommonResponse<PaginatedList<NotificationDto>>>();
        }
    }
}

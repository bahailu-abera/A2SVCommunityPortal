using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Waitlist.Dto;
using Application.Features.Waitlist.Query;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.WaitlistTest.Query
{
    public class GetAllWaitlistQueryHandlerTest
    {


        private readonly IMapper _mapper;
        private readonly Mock<IUnitOfWork> _mockRepo;
        private readonly GetAllWaitlistQueryHandler _handler;
        public GetAllWaitlistQueryHandlerTest()
        {
            _mockRepo = MockUnitOfWork.GetUnitOfWork();
            var mapperConfig = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _handler = new GetAllWaitlistQueryHandler(_mockRepo.Object, _mapper);

        }


        [Fact]
        public async Task GetAllWaitlist()
        {
            var result = await _handler.Handle(new GetAllWaitlistQuery(), CancellationToken.None);

            result.ShouldBeOfType<CommonResponse<List<WaitlistDto>>>();
            result.Value.Count().ShouldBe(2);

        }
    }
}

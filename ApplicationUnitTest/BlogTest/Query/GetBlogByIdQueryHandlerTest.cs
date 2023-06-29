using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Blogs.Dto;
using Application.Features.Blogs.Query;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using MediatR;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.BlogTest.Command
{
    public class GetBlogByIdQueryHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly GetBlogByIdQueryHandler _handler;

        public GetBlogByIdQueryHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new GetBlogByIdQueryHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task GetValidBlog()
        {
            var result = await _handler.Handle(new GetBlogByIdQuery() { Id = 1 }, CancellationToken.None);

            result.ShouldBeOfType<CommonResponse<BlogDto>>();
        }

        [Fact]
        public async Task GetInValidBlog()
        {
            var result = await _handler.Handle(new GetBlogByIdQuery() { Id = -1 }, CancellationToken.None);

            result.Value.ShouldBe(null);
        }
    }
}

using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Blogs.Command;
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
    public class GetAllBlogQueryHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly GetAllBlogQueryHandler _handler;

        public GetAllBlogQueryHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new GetAllBlogQueryHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task GetAllBlogs()
        {
            var result = await _handler.Handle(new GetAllBlogQuery() { }, CancellationToken.None);

            result.ShouldBeOfType<CommonResponse<List<BlogDto>>>();
        }
    }
}

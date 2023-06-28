using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Blogs.Command;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using MediatR;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.BlogTest.Command
{
    public class DeleteBlogCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly DeleteBlogCommandHandler _handler;

        public DeleteBlogCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new DeleteBlogCommandHandler(_mockUnitOfWork.Object, _mapper);
        }

        [Fact]
        public async Task DeleteValidBlog()
        {
            var blogs = await _mockUnitOfWork.Object.BlogRepo.GetAllAsync();
            var blogsCount = blogs.Count();

            var result = await _handler.Handle(new DeleteBlogCommand() { Id = 1 }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var blog = await _mockUnitOfWork.Object.BlogRepo.GetByIdAsync(1);
            blog.ShouldBe(null);
        }

        [Fact]
        public async Task DeleteInValidBlog()
        {
            var blogs = await _mockUnitOfWork.Object.BlogRepo.GetAllAsync();
            var blogsCount = blogs.Count();

            var result = await _handler.Handle(new DeleteBlogCommand() { Id = -1 }, CancellationToken.None);
            result.ShouldBe(null);

            blogs = await _mockUnitOfWork.Object.BlogRepo.GetAllAsync();

            blogs.Count().ShouldBe(blogsCount);
        }
    }
}

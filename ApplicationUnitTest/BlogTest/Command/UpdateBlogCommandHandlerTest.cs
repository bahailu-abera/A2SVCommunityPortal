using Application.Common;
using Application.Contracts.Persistence;
using Application.Features.Blogs.Command;
using Application.Features.Blogs.Dto;
using Application.Profiles;
using Application.UnitTest.Mocks;
using AutoMapper;
using MediatR;
using Moq;
using Shouldly;

namespace ApplicationUnitTest.BlogTest.Command
{
    public class UpdateBlogCommandHandlerTest
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly IMapper _mapper;
        private readonly UpdateBlogCommandHandler _handler;
        private readonly UpdateBlogDto _blogDto;

        public UpdateBlogCommandHandlerTest()
        {
            _mockUnitOfWork = MockUnitOfWork.GetUnitOfWork();

            var mapper = new MapperConfiguration(c =>
            {
                c.AddProfile<MappingProfile>();
            });

            _mapper = mapper.CreateMapper();

            _handler = new UpdateBlogCommandHandler(_mockUnitOfWork.Object, _mapper);

            _blogDto = new UpdateBlogDto
            {
                Title = "test title",
                Description = "test description",
            };
        }

        [Fact]
        public async Task UpdateValidBlog()
        {
            _blogDto.Id = 1;
            _blogDto.Title = "updated title";

            var result = await _handler.Handle(new UpdateBlogCommand() { Blog = _blogDto }, CancellationToken.None);
            result.ShouldBeOfType<CommonResponse<Unit>>();

            var blog = await _mockUnitOfWork.Object.BlogRepo.GetByIdAsync(1);

            blog.Title.ShouldBe("updated title");
        }

        [Fact]
        public async Task UpdateInValidBlog()
        {
            _blogDto.Id = -1;
            _blogDto.Title = "updated title";

            var result = await _handler.Handle(new UpdateBlogCommand() { Blog = _blogDto }, CancellationToken.None);

            result.ShouldBe(null);
        }
    }
}

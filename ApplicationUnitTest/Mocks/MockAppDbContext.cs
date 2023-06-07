using Application.Contracts.Persistence;
using Moq;

namespace ApplicationUnitTest.Mocks
{
    public static class MockAppDbContext
    {
        public static IAppDbContext GetAppDbContext()
        {
            var mockContext = new Mock<IAppDbContext>();
            return mockContext.Object;
        }
    }
}

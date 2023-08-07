using Domain.Entities;
using Microsoft.AspNetCore.Identity;

using Moq;

namespace ApplicationUnitTest.Mocks
{
    public static class MockUserManager
    {
        public static UserManager<AppUser> GetUserManager()
        {
            var AppUsers = new List<AppUser>
            {
                new AppUser
                {
                    Id = "1",
                    UserName = "user1",
                    Email = "email@email.com"
                }
            };

            var usermanager = new Mock<UserManager<AppUser>>(
                Mock.Of<IUserStore<AppUser>>(),
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null
            );

            usermanager
                .Setup(um => um.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync(new AppUser { Id = "user_id" });

            usermanager
                .Setup(um => um.CreateAsync(It.IsAny<AppUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

            usermanager.Setup(um => um.Users).Returns(AppUsers.AsQueryable());

            var user = usermanager.Object
                .CreateAsync(
                    new AppUser
                    {
                        Id = "userid",
                        Email = "email",
                        UserName = "email",
                        EmailConfirmed = false
                    },
                    "password"
                )
                .Result;

            return usermanager.Object;
        }
    }
}

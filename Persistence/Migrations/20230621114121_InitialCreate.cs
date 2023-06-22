using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Applications",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Contests",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Link = table.Column<string>(type: "text", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Divisions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Level = table.Column<int>(type: "integer", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Divisions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Files",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Url = table.Column<string>(type: "text", nullable: true),
                    Type = table.Column<string>(type: "text", nullable: true),
                    PublicId = table.Column<string>(type: "text", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Files", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Steps",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StepName = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    IsCompleted = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Steps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: true),
                    Content = table.Column<string>(type: "text", nullable: true),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Waitlists",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    AppUserId = table.Column<string>(type: "text", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Waitlists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Waitlists_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    ContestId = table.Column<long>(type: "bigint", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Contests_ContestId",
                        column: x => x.ContestId,
                        principalTable: "Contests",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Standings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Rank = table.Column<int>(type: "integer", nullable: false),
                    QuestionsSolved = table.Column<int>(type: "integer", nullable: false),
                    ContestId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Standings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Standings_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Standings_Contests_ContestId",
                        column: x => x.ContestId,
                        principalTable: "Contests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    Capacity = table.Column<int>(type: "integer", nullable: false),
                    MembersCount = table.Column<int>(type: "integer", nullable: false),
                    TelegramLink = table.Column<string>(type: "text", nullable: true),
                    DivisionId = table.Column<long>(type: "bigint", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Groups_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubSteps",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SubStepName = table.Column<string>(type: "text", nullable: true),
                    MainStepId = table.Column<long>(type: "bigint", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    IsCompleted = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubSteps_Steps_MainStepId",
                        column: x => x.MainStepId,
                        principalTable: "Steps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Submissions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContestId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    QuestionId = table.Column<long>(type: "bigint", nullable: false),
                    Link = table.Column<string>(type: "text", nullable: true),
                    When = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Verdict = table.Column<string>(type: "text", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Submissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Submissions_Contests_ContestId",
                        column: x => x.ContestId,
                        principalTable: "Contests",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Submissions_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AppUserId = table.Column<string>(type: "text", nullable: false),
                    FullName = table.Column<string>(type: "text", nullable: false),
                    AvatarUploadedFileId = table.Column<long>(type: "bigint", nullable: true),
                    TelegramUsername = table.Column<string>(type: "text", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: false),
                    University = table.Column<string>(type: "text", nullable: true),
                    Department = table.Column<string>(type: "text", nullable: true),
                    GraduationYear = table.Column<int>(type: "integer", nullable: true),
                    FavoriteLanguage = table.Column<string>(type: "text", nullable: true),
                    CvUploadedFileId = table.Column<long>(type: "bigint", nullable: true),
                    ShortBio = table.Column<string>(type: "text", nullable: true),
                    LeetCodeHandle = table.Column<string>(type: "text", nullable: true),
                    HackerrankHandle = table.Column<string>(type: "text", nullable: true),
                    CodeforcesHandle = table.Column<string>(type: "text", nullable: false),
                    GitHubHandle = table.Column<string>(type: "text", nullable: true),
                    LinkedInHandle = table.Column<string>(type: "text", nullable: true),
                    GroupId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserProfiles_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserProfiles_Files_AvatarUploadedFileId",
                        column: x => x.AvatarUploadedFileId,
                        principalTable: "Files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserProfiles_Files_CvUploadedFileId",
                        column: x => x.CvUploadedFileId,
                        principalTable: "Files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserProfiles_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "6123c2b5bf21e81f7ccf9385", null, "Student", "STUDENT" },
                    { "6123c2c9bf21e81f7ccf9386", null, "HeadOfEducation", "HEAD_OF_EDUCATION" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "081a6808-340a-4e59-b8b5-4ef0f7aa7329", 0, "4bb04f64-fb0d-4850-9e88-633d64b6f26e", "fizzat1b@jimdo.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEGPyS2UGM8MVm0KvFUFOUFDMODRtTrRTYitSLagYojnv0WMw5DUWoK34bjki3BoXPg==", null, false, "77a24138-2064-41c4-bce0-4ac3ecd4eb06", false, "fizzat1b@jimdo.com" },
                    { "1b614202-8c1a-4514-af7b-697f7d28ec45", 0, "156270b1-6782-48e6-b7e4-c9d32bbc1520", "eneedhamg@meetup.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEM8YvvYe/w+jShFPNxqpYBwi3x/rLGS8aeh63jcpYeATj3cnbhERiXwsf37gVbR39Q==", null, false, "ad9e8342-82a2-4745-b65b-61199a4bd384", false, "eneedhamg@meetup.com" },
                    { "24169c34-a24a-46f8-a725-932e6f2978bc", 0, "2c0e2ff9-136a-4dfb-a49e-cbb9b4a0ece1", "ischmuhly@ibm.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEIQsfD0PxLVSlXvaW/E/6L3IIRQ2sxe0dZo+8Q02ebembu6CG83tnfd2+7uJ8s3qCQ==", null, false, "41c4178f-99a5-4452-ad95-d1ad0302f512", false, "ischmuhly@ibm.com" },
                    { "28278874-1884-481e-9793-81b9e94c215c", 0, "467229eb-3cc5-44b2-9e39-c2897c8397c4", "fstanes1c@hubpages.com", true, false, null, null, null, "AQAAAAIAAYagAAAAENJvNGIFynon//PJTY9OXg3djrFS1ddFmTnBSRU9hv3FZ/3tAzgq8yCN3p4Jy1t1oQ==", null, false, "3a4526b7-4fec-4527-9908-35c3948d7920", false, "fstanes1c@hubpages.com" },
                    { "2ad6c356-cec4-4a53-b3d7-dd8bae7c22b8", 0, "062b0975-3e83-4cdc-89c2-0a3940ccf812", "kwenban14@earthlink.net", true, false, null, null, null, "AQAAAAIAAYagAAAAEGadSZ7tvJnEySCsFJFHTQOrjcI1/0FTt8skPCx8AqC41HOrcficiiw2BsAK27Ly2w==", null, false, "cd069e8d-7e64-45eb-bb9f-46db345ccbb8", false, "kwenban14@earthlink.net" },
                    { "2c41ec58-5a5b-4724-a111-ac8660eff8d6", 0, "a1d9fd58-f1fe-4553-bf1b-0cd62b4969ba", "llimmingp@imgur.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEKDMytAVkSXJDS9Sp4pV8WI4VaeWGXUXzv+Ev7H6JclkFHGeTJcF9illtYGo0jmXEQ==", null, false, "af648e29-33a1-4b15-93ab-9aa3cc20bddf", false, "llimmingp@imgur.com" },
                    { "31c1d68b-c465-4883-8387-9d9cacac22f0", 0, "3a5a4794-c5c5-4068-9a50-25643382631d", "jringham1@skyrock.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEPpDu87YKAZ2RTUyA3Wnt4CIdaO4AWoZ5RpDRDyQLxRpJb4gJp8L+IT90wIZZL3k4Q==", null, false, "d4154f8b-a784-4ff7-bbb9-1bc6ef51e304", false, "jringham1@skyrock.com" },
                    { "3434e104-0710-4df9-b827-10cfddbecb27", 0, "e613a7a2-cd5f-4fa2-984d-9496694693f0", "rguillon16@indiatimes.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEJCwc2cd5JlFcfZGGNXH3XfYgS0oRzHBT0A5uNjNqBgUC8OWby/9GNNdr1SYgJkVFA==", null, false, "c51f5f63-7629-42ce-b397-536671111b37", false, "rguillon16@indiatimes.com" },
                    { "3a94b9e9-dbae-4bbb-a704-22db0e7e416d", 0, "5a6bda02-7fd1-407c-9706-cdd9ff5c2c17", "cdeakins7@slashdot.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEB23+o5yW8pI5rSplF7S5S1mOpMZ/gQbHpyD0JL1iB+GY59D4gQkwPImPPbn0uohgg==", null, false, "9ba48b74-0720-404c-8e90-741a71b61e50", false, "cdeakins7@slashdot.org" },
                    { "3d610054-1ffb-48ae-9198-94d62c1e428e", 0, "17cf2bb9-a47c-4087-9a20-6c19695682d2", "vsimpkin4@elpais.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEL0YChXnCTWB7R9a/hVRv13yplEmPtk002CizihZ69d263bjpv3lG9VJzE/6Uni/6g==", null, false, "578a640a-0d14-4eec-8f1d-2283159dc1f0", false, "vsimpkin4@elpais.com" },
                    { "45fbd00f-0876-44aa-a600-c3bed051f081", 0, "3bc1fef7-726b-4e44-a96f-7d371eebca74", "dmanske10@prnewswire.com", true, false, null, null, null, "AQAAAAIAAYagAAAAECFMfPFD5v2VMAnGj/vViu7yVvT2SrIBpDt+1cYfkL1LWO4ruJwPkzduGPWmUlSAcg==", null, false, "7dc3f6a9-88d8-42bb-89ae-22e1e71d56bb", false, "dmanske10@prnewswire.com" },
                    { "490d3988-e765-4cd2-ac85-93f349ac7451", 0, "25a2adc3-31a7-474a-b0e5-da800c4c689d", "ctozers@engadget.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEABGJsGKTzQf5Btn4BKUmuzkd3REZ42WIHRp7ZOJHLiID1lJkNEP42dhnLoCiSA9Cw==", null, false, "d62c4a5b-0288-4bd8-a534-c8c1905cc8d3", false, "ctozers@engadget.com" },
                    { "51004c20-8451-40af-92a7-86d6ce8bc432", 0, "0a00858f-ab08-43cc-8b4c-901ae11e7dff", "kcarrington5@163.com", true, false, null, null, null, "AQAAAAIAAYagAAAAECtM4KIgyWcUsY4Jrbp+Gl47NFVLTlhnVOY8uydWI8+PujunzwGrHBh7qngyLZ3Yqg==", null, false, "dd51a4bb-04b5-4f16-b35e-c3d19c817a78", false, "kcarrington5@163.com" },
                    { "541fd999-f49c-4bd9-a779-78001287765f", 0, "ac921c6a-9dec-4e6c-8e11-cb3014739e45", "jsmales2@webeden.co.uk", true, false, null, null, null, "AQAAAAIAAYagAAAAEHDsBuO5IZ7kR35CmsWXjEKCkM8QSHf2LaKxgRcU1o+b1eW2r4+hpnOL6o5DolTEfg==", null, false, "0c4b87a8-9fe5-484f-93a9-dfea93ea4eb7", false, "jsmales2@webeden.co.uk" },
                    { "56c6f41b-3305-4444-8642-0cbf75e16fa9", 0, "4cf2cc52-2e9f-49b8-95cf-4273bab75f56", "kdogetu@bbc.co.uk", true, false, null, null, null, "AQAAAAIAAYagAAAAEBJ6/jXHV98g7etk6ZBrMZ+BNTXcEPLrMzTGpkFQ34s5j2FEOZN3l3f7vNIv9mfYEA==", null, false, "caafdb67-7123-48b6-9a88-b45dcb7bf5c8", false, "kdogetu@bbc.co.uk" },
                    { "662c4660-0e4d-44ca-900c-0baef565c6e6", 0, "7d8bcce6-4daf-4e0b-a784-e156e6d87208", "rdarvillel@theatlantic.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEOF8nMigjumIMeNVTjULxWmdrEmUDFYO+1nK2GpFY2xMCKVv8i3rbafJAieUNH4BOQ==", null, false, "6d8a34e0-8d52-4744-a07b-de57fb20a8bd", false, "rdarvillel@theatlantic.com" },
                    { "66fc10fd-e393-4f0a-84b0-98f3b5a3d143", 0, "9371eb26-25ff-471b-8e86-24bbbd24a647", "wbearwardr@comsenz.com", true, false, null, null, null, "AQAAAAIAAYagAAAAECLe3/2dV9AgOKuw7H6b1pNrDKeQFwtlEUceEDoPYiHCj4W21JqPsdXslaaCh6y2yA==", null, false, "f4628937-8609-46b1-854a-e6f7e95f5cca", false, "wbearwardr@comsenz.com" },
                    { "67174e9f-431a-466e-a57c-6427067bfc69", 0, "7682958c-68c9-4583-96a9-624c21f8f27b", "hcosgreavek@over-blog.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEOtuzCug1KcRB7REui0aO/SKY/dMHp+wrW/YcKmE0sd/8bX7SiNEy2kmL98JyFACLg==", null, false, "26a8e5dd-1dc6-456b-9f43-1daa9f3b5275", false, "hcosgreavek@over-blog.com" },
                    { "67eca40d-b9b1-4fc8-9cc6-49b2fa770bd2", 0, "54321273-3a0c-42b0-8c7a-8f45225fdc8d", "gfyfielde@cafepress.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEG+b+jLVURmycKxFS4a9tr9JbYFHcpSPQlbwgg/gEGRSo4HlTPzIlyCCrUBkWzAfmg==", null, false, "a8f0c7ab-a3e9-4c00-a654-5c8339f5e517", false, "gfyfielde@cafepress.com" },
                    { "6a0d3ebc-ca9b-4582-bbba-8734d0223b41", 0, "5c8253c4-dcfd-424a-98c4-795bfbbebeaf", "gklugeb@microsoft.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEOUdvs8WURUTOVET0110nJ1yjJF93/fnSxVcMMeBprKeb+1doxFD8S9GzWym70Kt6Q==", null, false, "b7db60bf-ed39-42c7-bfd6-dd1669d48fb9", false, "gklugeb@microsoft.com" },
                    { "6cda3a2f-7220-4937-9b87-785f49f07e5d", 0, "9dd769bc-c04f-46b0-b9c7-ba24ce2f14a9", "gnewton11@samsung.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEK1iQiAkNONj0tB6MpZmJpa0TK8uEzzisx9gQ+t+1pV8RHQp5mes5u5kFCvTPYiFmQ==", null, false, "420ae2d8-3c01-4a31-a8b2-033e52afd2ae", false, "gnewton11@samsung.com" },
                    { "6decce51-2744-42db-94e8-7294b113f9c7", 0, "661f9676-3eae-4412-964c-4c9ec2f4844d", "mtennisonm@ezinearticles.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEJIHM8rg0SDIBYimh04+RHWwHDwFF9ByVvZMEUT7w30Pjtio2Zs3o0UtkNYXbEwM4g==", null, false, "e273d2c4-b890-47e1-b910-019961606ec8", false, "mtennisonm@ezinearticles.com" },
                    { "6e122525-7fa5-4325-b688-af91c12283b6", 0, "fd879ae4-1237-4795-ad4e-75ab1f804b21", "fhellyer19@quantcast.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEHIfdqWA2sr9J8zuR6NDvaz3JdIN2JyPEnvQfKzf3MH4AM6wCxcnqxPZA72LXKhgLQ==", null, false, "89e20abc-38f4-426f-9307-9f3e4ba44085", false, "fhellyer19@quantcast.com" },
                    { "708c6e2e-d98a-4ecd-a2b1-7790bac1ff62", 0, "b8ea6cad-7630-4629-8b03-e90064ad29f2", "dnovaceko@bizjournals.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEG8lCNsVcodqLyvR6tBiNEAVYJpqUndj+hkX5H5iSRF330gCJoubTL4icOsWGCVHzQ==", null, false, "8cd26142-2695-4e4f-95d8-6ce5be2d58b9", false, "dnovaceko@bizjournals.com" },
                    { "7f8e50b6-02dd-4a82-bdc2-87432466460c", 0, "9b1e66fa-5edb-443b-9594-b21705f5ac68", "emcavina@google.nl", true, false, null, null, null, "AQAAAAIAAYagAAAAEMJ2qZAxIfoUF9hdJlAgnBarJyGKrxYPJbeTPjNn20gWBDIh2ifdJQzISDPpdnGsmQ==", null, false, "98d86d18-e369-4ece-9b49-b2004c818811", false, "emcavina@google.nl" },
                    { "800f6b1c-3b08-4711-b604-6e943ac4fa70", 0, "40b262d0-c394-41b7-a9e4-c5991b1635cf", "npett17@kickstarter.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEGEvfTTT/h/xi/KApIugMjR08PWxoaItsPxzX5j00YDIkXY0vtkvYX1mk/zSwFKLJQ==", null, false, "17b88ed6-6d5e-40d1-bdd6-4e7b5f9ae29e", false, "npett17@kickstarter.com" },
                    { "820477e9-5fb2-4706-85e2-bf83dfb4a343", 0, "9cea66ec-315d-42cb-b26f-a773a08f40de", "myurinovz@lulu.com", true, false, null, null, null, "AQAAAAIAAYagAAAAECfGuAdmWhONHRNyUIzT4yugcNmgtPatR+5tgMe6XFTLPVsGlN9/xfgQi55HFZA+WQ==", null, false, "241e5e3f-4aa7-4613-84f6-a75813980afb", false, "myurinovz@lulu.com" },
                    { "8a8a6fcd-d73d-4e1f-8e60-669e1bbc2e0d", 0, "3879e239-8adf-479d-a634-2145832c5662", "bhanning12@washington.edu", true, false, null, null, null, "AQAAAAIAAYagAAAAEBfMGdF3WXM+OGkk7RV9Jp/g6EiYNcp3KU6WJS3/DBaOZ8lMuoEcJhQ6EMG/NsdIdg==", null, false, "2aa729ba-8c1b-4ac6-95c9-2459f519f00b", false, "bhanning12@washington.edu" },
                    { "8bfc7072-d0c6-432d-85ca-97074d55b4ab", 0, "cbadc1cf-7324-48e2-ae36-bafc92813b43", "bstanier1a@archive.org", true, false, null, null, null, "AQAAAAIAAYagAAAAECqKJrEcrCkZbpOyM3uP3rp9K4BNNh23Z04FZNa9ha4rMGGYYtGV8tg9dL5q2AjE7Q==", null, false, "205b3d78-9595-49af-b174-45975e3914d7", false, "bstanier1a@archive.org" },
                    { "90a95bfb-284f-45a8-a7dd-3fcbf897adf0", 0, "03e6cb3c-55b3-4831-915d-813468a2a590", "tplewman1d@cpanel.net", true, false, null, null, null, "AQAAAAIAAYagAAAAEB2l2kqMRMjAsTUa8VnbHABI/ProV5pOS4jPre75rKWL2A19dNf/qqqGqlFJlm4ZZQ==", null, false, "6a1a454e-fb77-415b-a5c3-5002d370215d", false, "tplewman1d@cpanel.net" },
                    { "9ab0426b-6314-44fc-8fdc-1b953ab97ce9", 0, "0e148347-b4fb-454c-8d1e-a624baf8349d", "kkollasc@ucsd.edu", true, false, null, null, null, "AQAAAAIAAYagAAAAEEjZr5o/xjnGkzxhGctY2ykcPVldTM4hYWNsH10lWVVbaDOVGfEbTW8urRdxwhT3Xg==", null, false, "112770a6-1adf-4db8-8b4a-1bffa8ec5601", false, "kkollasc@ucsd.edu" },
                    { "9c46ab79-52e6-4c40-ada0-09653f370f3b", 0, "ac1e8fcd-0bae-4584-9a21-c0baec9d0da1", "dspere6@artisteer.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEKCTScDIj6UgEp7llo1K8BYNxtE9W27HRzOGZgP/GUHK4x52A6MbYKt+CY0GXGF94w==", null, false, "a755b5ec-602a-4ac6-9327-d40c26165803", false, "dspere6@artisteer.com" },
                    { "9eedbdcb-8be5-409a-97e5-877123342df9", 0, "d4f22eca-4872-4c00-9c78-6e8b43f04d63", "lloney8@istockphoto.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEMdpjWgTeyXL5NsjDUtCiUrwK4+dM2wpOsF9ocrEAn8GLspDDr9vGe++jf/NubVQ1Q==", null, false, "561b7a24-623d-4a19-ac72-44cb072876f5", false, "lloney8@istockphoto.com" },
                    { "a2f81a56-16d2-45cf-a804-8b2c7190ebcc", 0, "9ef84e95-d268-4d32-81a6-8770b773f4eb", "ccalderheadj@wikia.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEOAFcf7g5sUa5g8lM8zIdiEXsrMwWF8Jn8FYEqh2x8kik65bsY3C4F7lYaCD9XdE2A==", null, false, "89be3350-a76e-418a-8a8f-e046d0f33f89", false, "ccalderheadj@wikia.com" },
                    { "a3a770a5-cfe8-47b2-9842-0620438be419", 0, "991ef3df-4fec-45c1-b318-8bc1300db06b", "kgarretd@gnu.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEH+f1/dI0EGMuKJUOOwQ7plYFE/PD7aVJ80Jfy0Sj9wyO0EBiWzqyHTgJrPIQRhwZw==", null, false, "972dc4d9-1c4b-4fd4-a6f9-821f6d536cb2", false, "kgarretd@gnu.org" },
                    { "a4ef47c3-6294-4fd1-a655-f176f857413d", 0, "884941b3-8bda-41e5-99b2-b3aaef51de36", "bmabbottn@sfgate.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEDbtV/lCFyesKJJXPa8CLwZVU+1lNyF19rF6I7Om0OJEpx1MDsTshykRH/BmKGnI2g==", null, false, "e2f0b4cc-cc8b-4a58-bc5c-448fc1575e49", false, "bmabbottn@sfgate.com" },
                    { "a56db660-2f77-4362-95ed-87db84c1d324", 0, "e65e8394-e74a-40a0-9585-965e52446d48", "jpashler13@mozilla.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEHn8dXkTyO/GSdYRLHbul0XuVLRk1zaK9PB8SYAZAsjjS09yAKZ1jJZjjvHqw389JA==", null, false, "a423b81f-af99-451d-abba-6ae9f4f69c8b", false, "jpashler13@mozilla.org" },
                    { "a8fd9551-d644-42ae-a2b9-a158c410295f", 0, "8de81e18-43a1-4832-98e1-ea67a1591d80", "tcamilletti18@addtoany.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEHw/cCFDnNz6TGqf6I2XnJkg/jL2f6q8/STaw8/X05dW8a2FgeZGj7MOIiglTd+Glg==", null, false, "ca3638e5-31ce-4ba2-8f19-c191fa31b58c", false, "tcamilletti18@addtoany.com" },
                    { "b539e698-e163-4256-9d8a-8b0914f4b562", 0, "08074086-30be-429d-8d6c-152ce9d28b80", "fguilliattx@businessweek.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEI9yxWvhh71zZxDEr+hGCEONsPaj9f3X+GcK24vRY1dod3mdyWrrQSQE86uevuGI8g==", null, false, "c5b91d80-690d-4cff-b471-8a55aa6eb1f0", false, "fguilliattx@businessweek.com" },
                    { "bba3514d-0def-46d0-b040-a0ea166de427", 0, "a789bb0c-044e-4e42-8d09-85836949c45a", "dtomaellow@statcounter.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEDdw7MPPVNkkRJEPiu9YWkYk5dogIMVLfBstfHJyguet4WeebVwOLNEzrGSwFirr3g==", null, false, "53a36e7f-2b4a-4ad2-934a-d2730e65fe05", false, "dtomaellow@statcounter.com" },
                    { "c3b94c40-d5c3-45d9-b6fb-6035a05b1daf", 0, "5e138b55-1d11-4c5e-a00f-63769ec18927", "hwitt3@creativecommons.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEDHjFFIdreuFNBhGI3Y0ISYTS/LMMosSJejCBq1qkcrLdlOuVvL+BX5+rutK/ZBHjQ==", null, false, "38767750-2715-48fd-97fb-d087319c51c4", false, "hwitt3@creativecommons.org" },
                    { "c5df019c-86fc-421c-a21a-7b6b616c1170", 0, "a652356c-61f1-43dc-a4e4-bfcccd8db0c2", "jarstingallf@mediafire.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEJ5r0te42B0xERwHJkyecMNWuJVEYRFokrphDQAWjT/CTvUgr7rfyfQAMHxq2THIDg==", null, false, "2f01d0e8-2c56-4bad-9469-1974ef7a1583", false, "jarstingallf@mediafire.com" },
                    { "cf5b10cf-683a-4050-8ef3-7dd90dee43cc", 0, "9a327063-30c1-4492-b199-d7a6fd669971", "asedwortht@phoca.cz", true, false, null, null, null, "AQAAAAIAAYagAAAAEKTOZmyqmgp2YV3gs+xyuKmDOAYGSfZdcuLIAzWbe0d8STx7GjOtTsxqqHlg6GdFqA==", null, false, "17beb6a8-1bfe-475f-a9d4-96f69471bc6e", false, "asedwortht@phoca.cz" },
                    { "d31378ea-d07e-4fe6-b16d-57b9f8d7ea5c", 0, "2e4d135b-da19-41be-a346-d818c80d3d69", "sartoisi@about.me", true, false, null, null, null, "AQAAAAIAAYagAAAAEB1YROqkHHm5hz/leQw8mmdUbSk1pTW2YH2S1wABpzzyLUSRQUzOkkmx4N7aG4INYQ==", null, false, "7b50a1b3-b754-47f4-a2e9-b35ffec14780", false, "sartoisi@about.me" },
                    { "e6c52d57-24b6-4524-be10-eb7bce4d3217", 0, "9f8e6481-42e0-4da8-9758-6521ec88f907", "admin@localhost.com", true, false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEKCdG1FyaDH4PM/YBlGlgLYf/ZaWKiPhU1RCJcJcgdmikz1RWGWVDCk+WXomFEM8+Q==", null, false, "76d9d97c-a545-4389-bd95-f1356dc8e2a9", false, "admin@localhost.com" },
                    { "e8d25102-d07d-4f11-9f86-b2b79d69db7c", 0, "19e5543e-fdf2-4631-a685-5ac9991c2fc8", "ksheekeyh@dot.gov", true, false, null, null, null, "AQAAAAIAAYagAAAAEJ75xImOhH/cQ3e1gJ/rfBCVjZ1DHn0z6oPHwA/XT7LxxIgRAMpIjSzpQZEHbhUbHg==", null, false, "ae39f45a-9d9b-4ce1-a180-25437ee0de08", false, "ksheekeyh@dot.gov" },
                    { "ebc07865-a3c0-41c5-aee6-d6159538212c", 0, "92296a1d-2418-4e00-881a-3f52b3bba790", "mcreek15@cpanel.net", true, false, null, null, null, "AQAAAAIAAYagAAAAECibR0zC19dH9p+lOgDyfrNDU3ThWEtxKmCR0JKkYie/cyaq5MxrOi3OsnGp5hgAXA==", null, false, "001e7107-a0b1-44b3-b0d1-4aab5db21c9d", false, "mcreek15@cpanel.net" },
                    { "f0add835-acd5-4e6b-b50b-7956945a44ca", 0, "1c077c57-7f39-4203-b2f8-bef12b6bb996", "kdablinq@wikia.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEAcIgNxVfnYHgmQwDerfdpMDarbIW+pwIP8YawUNd6V5s8kddZ0Y//gENMG3jbC8Xw==", null, false, "9ed104dd-1981-446b-b4a6-d01d51d72072", false, "kdablinq@wikia.com" },
                    { "f3ed2dcd-fbb3-4545-85ca-4709c0624818", 0, "10def52d-5952-4e7d-90c2-8187850408dd", "jmyrick0@edublogs.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEGJ/5A46Ydn/uSEJSd5dPqMlOY5YtpEbGOjHwR5XC3w+YkWs5HUBz4H9DC/rGIUZVw==", null, false, "590edafc-8703-4b58-ba19-27478b21e92b", false, "jmyrick0@edublogs.org" },
                    { "f7355c55-1d35-4a22-8b9d-f1eae76a6d64", 0, "57ad14ee-c0a8-462c-88de-ca5ea16962a9", "emolinesv@stanford.edu", true, false, null, null, null, "AQAAAAIAAYagAAAAEIyPJmlwD1FAvEQ9sbBtasEzlp7vSgusVWKap9reQiKd6/W4BconP1eV7Rr48N2WoA==", null, false, "93678bf6-8bb5-4195-828a-ba6846102f9d", false, "emolinesv@stanford.edu" },
                    { "fc3d628c-963e-4038-9ce4-60df84e978a4", 0, "82f2068a-a196-4c7b-a2fa-00aa9918fa3a", "pmanuelli9@samsung.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEMUjIshBJNA2lf8OUPOOrA+Sj61lIrttjQC3ViRcEL0SB4cn6+nQG71iqul1WNAbGQ==", null, false, "28e0e0aa-f8b5-465c-93af-fd6f7e49a398", false, "pmanuelli9@samsung.com" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "6123c2b5bf21e81f7ccf9385", "081a6808-340a-4e59-b8b5-4ef0f7aa7329" },
                    { "6123c2b5bf21e81f7ccf9385", "1b614202-8c1a-4514-af7b-697f7d28ec45" },
                    { "6123c2b5bf21e81f7ccf9385", "24169c34-a24a-46f8-a725-932e6f2978bc" },
                    { "6123c2b5bf21e81f7ccf9385", "28278874-1884-481e-9793-81b9e94c215c" },
                    { "6123c2b5bf21e81f7ccf9385", "2ad6c356-cec4-4a53-b3d7-dd8bae7c22b8" },
                    { "6123c2b5bf21e81f7ccf9385", "2c41ec58-5a5b-4724-a111-ac8660eff8d6" },
                    { "6123c2b5bf21e81f7ccf9385", "31c1d68b-c465-4883-8387-9d9cacac22f0" },
                    { "6123c2b5bf21e81f7ccf9385", "3434e104-0710-4df9-b827-10cfddbecb27" },
                    { "6123c2b5bf21e81f7ccf9385", "3a94b9e9-dbae-4bbb-a704-22db0e7e416d" },
                    { "6123c2b5bf21e81f7ccf9385", "3d610054-1ffb-48ae-9198-94d62c1e428e" },
                    { "6123c2b5bf21e81f7ccf9385", "45fbd00f-0876-44aa-a600-c3bed051f081" },
                    { "6123c2b5bf21e81f7ccf9385", "490d3988-e765-4cd2-ac85-93f349ac7451" },
                    { "6123c2b5bf21e81f7ccf9385", "51004c20-8451-40af-92a7-86d6ce8bc432" },
                    { "6123c2b5bf21e81f7ccf9385", "541fd999-f49c-4bd9-a779-78001287765f" },
                    { "6123c2b5bf21e81f7ccf9385", "56c6f41b-3305-4444-8642-0cbf75e16fa9" },
                    { "6123c2b5bf21e81f7ccf9385", "662c4660-0e4d-44ca-900c-0baef565c6e6" },
                    { "6123c2b5bf21e81f7ccf9385", "66fc10fd-e393-4f0a-84b0-98f3b5a3d143" },
                    { "6123c2b5bf21e81f7ccf9385", "67174e9f-431a-466e-a57c-6427067bfc69" },
                    { "6123c2b5bf21e81f7ccf9385", "67eca40d-b9b1-4fc8-9cc6-49b2fa770bd2" },
                    { "6123c2b5bf21e81f7ccf9385", "6a0d3ebc-ca9b-4582-bbba-8734d0223b41" },
                    { "6123c2b5bf21e81f7ccf9385", "6cda3a2f-7220-4937-9b87-785f49f07e5d" },
                    { "6123c2b5bf21e81f7ccf9385", "6decce51-2744-42db-94e8-7294b113f9c7" },
                    { "6123c2b5bf21e81f7ccf9385", "6e122525-7fa5-4325-b688-af91c12283b6" },
                    { "6123c2b5bf21e81f7ccf9385", "708c6e2e-d98a-4ecd-a2b1-7790bac1ff62" },
                    { "6123c2b5bf21e81f7ccf9385", "7f8e50b6-02dd-4a82-bdc2-87432466460c" },
                    { "6123c2b5bf21e81f7ccf9385", "800f6b1c-3b08-4711-b604-6e943ac4fa70" },
                    { "6123c2b5bf21e81f7ccf9385", "820477e9-5fb2-4706-85e2-bf83dfb4a343" },
                    { "6123c2b5bf21e81f7ccf9385", "8a8a6fcd-d73d-4e1f-8e60-669e1bbc2e0d" },
                    { "6123c2b5bf21e81f7ccf9385", "8bfc7072-d0c6-432d-85ca-97074d55b4ab" },
                    { "6123c2b5bf21e81f7ccf9385", "90a95bfb-284f-45a8-a7dd-3fcbf897adf0" },
                    { "6123c2b5bf21e81f7ccf9385", "9ab0426b-6314-44fc-8fdc-1b953ab97ce9" },
                    { "6123c2b5bf21e81f7ccf9385", "9c46ab79-52e6-4c40-ada0-09653f370f3b" },
                    { "6123c2b5bf21e81f7ccf9385", "9eedbdcb-8be5-409a-97e5-877123342df9" },
                    { "6123c2b5bf21e81f7ccf9385", "a2f81a56-16d2-45cf-a804-8b2c7190ebcc" },
                    { "6123c2b5bf21e81f7ccf9385", "a3a770a5-cfe8-47b2-9842-0620438be419" },
                    { "6123c2b5bf21e81f7ccf9385", "a4ef47c3-6294-4fd1-a655-f176f857413d" },
                    { "6123c2b5bf21e81f7ccf9385", "a56db660-2f77-4362-95ed-87db84c1d324" },
                    { "6123c2b5bf21e81f7ccf9385", "a8fd9551-d644-42ae-a2b9-a158c410295f" },
                    { "6123c2b5bf21e81f7ccf9385", "b539e698-e163-4256-9d8a-8b0914f4b562" },
                    { "6123c2b5bf21e81f7ccf9385", "bba3514d-0def-46d0-b040-a0ea166de427" },
                    { "6123c2b5bf21e81f7ccf9385", "c3b94c40-d5c3-45d9-b6fb-6035a05b1daf" },
                    { "6123c2b5bf21e81f7ccf9385", "c5df019c-86fc-421c-a21a-7b6b616c1170" },
                    { "6123c2b5bf21e81f7ccf9385", "cf5b10cf-683a-4050-8ef3-7dd90dee43cc" },
                    { "6123c2b5bf21e81f7ccf9385", "d31378ea-d07e-4fe6-b16d-57b9f8d7ea5c" },
                    { "6123c2c9bf21e81f7ccf9386", "e6c52d57-24b6-4524-be10-eb7bce4d3217" },
                    { "6123c2b5bf21e81f7ccf9385", "e8d25102-d07d-4f11-9f86-b2b79d69db7c" },
                    { "6123c2b5bf21e81f7ccf9385", "ebc07865-a3c0-41c5-aee6-d6159538212c" },
                    { "6123c2b5bf21e81f7ccf9385", "f0add835-acd5-4e6b-b50b-7956945a44ca" },
                    { "6123c2b5bf21e81f7ccf9385", "f3ed2dcd-fbb3-4545-85ca-4709c0624818" },
                    { "6123c2b5bf21e81f7ccf9385", "f7355c55-1d35-4a22-8b9d-f1eae76a6d64" },
                    { "6123c2b5bf21e81f7ccf9385", "fc3d628c-963e-4038-9ce4-60df84e978a4" }
                });

            migrationBuilder.InsertData(
                table: "UserProfiles",
                columns: new[] { "Id", "AppUserId", "AvatarUploadedFileId", "CodeforcesHandle", "Country", "CvUploadedFileId", "Department", "FavoriteLanguage", "FullName", "GitHubHandle", "GraduationYear", "GroupId", "HackerrankHandle", "LeetCodeHandle", "LinkedInHandle", "PhoneNumber", "ShortBio", "TelegramUsername", "University" },
                values: new object[,]
                {
                    { 1L, "e6c52d57-24b6-4524-be10-eb7bce4d3217", null, "a2sv", null, null, null, null, "Admin", null, null, null, null, null, null, "+251937363056", null, "a2sv_community_official", null },
                    { 2L, "f3ed2dcd-fbb3-4545-85ca-4709c0624818", null, "jmyrick0", null, null, null, null, "Joela Myrick", null, null, null, null, null, null, "+629231795610", null, "jmyrick0", null },
                    { 3L, "31c1d68b-c465-4883-8387-9d9cacac22f0", null, "jringham1", null, null, null, null, "Jabez Ringham", null, null, null, null, null, null, "+862506871958", null, "jringham1", null },
                    { 4L, "541fd999-f49c-4bd9-a779-78001287765f", null, "jsmales2", null, null, null, null, "Julieta Smales", null, null, null, null, null, null, "+849804317020", null, "jsmales2", null },
                    { 5L, "c3b94c40-d5c3-45d9-b6fb-6035a05b1daf", null, "hwitt3", null, null, null, null, "Hastie Witt", null, null, null, null, null, null, "+625975424155", null, "hwitt3", null },
                    { 6L, "3d610054-1ffb-48ae-9198-94d62c1e428e", null, "vsimpkin4", null, null, null, null, "Verla Simpkin", null, null, null, null, null, null, "+528361086883", null, "vsimpkin4", null },
                    { 7L, "51004c20-8451-40af-92a7-86d6ce8bc432", null, "kcarrington5", null, null, null, null, "Karlen Carrington", null, null, null, null, null, null, "+557548482689", null, "kcarrington5", null },
                    { 8L, "9c46ab79-52e6-4c40-ada0-09653f370f3b", null, "dspere6", null, null, null, null, "Dacy Spere", null, null, null, null, null, null, "+71016696481", null, "dspere6", null },
                    { 9L, "3a94b9e9-dbae-4bbb-a704-22db0e7e416d", null, "cdeakins7", null, null, null, null, "Cindi Deakins", null, null, null, null, null, null, "+3586291248608", null, "cdeakins7", null },
                    { 10L, "9eedbdcb-8be5-409a-97e5-877123342df9", null, "lloney8", null, null, null, null, "Lou Loney", null, null, null, null, null, null, "+9763805721494", null, "lloney8", null },
                    { 11L, "fc3d628c-963e-4038-9ce4-60df84e978a4", null, "pmanuelli9", null, null, null, null, "Peadar Manuelli", null, null, null, null, null, null, "+868618896541", null, "pmanuelli9", null },
                    { 12L, "7f8e50b6-02dd-4a82-bdc2-87432466460c", null, "emcavina", null, null, null, null, "Erhard McAvin", null, null, null, null, null, null, "+624757583071", null, "emcavina", null },
                    { 13L, "6a0d3ebc-ca9b-4582-bbba-8734d0223b41", null, "gklugeb", null, null, null, null, "Golda Kluge", null, null, null, null, null, null, "+6853198779274", null, "gklugeb", null },
                    { 14L, "9ab0426b-6314-44fc-8fdc-1b953ab97ce9", null, "kkollasc", null, null, null, null, "Kathie Kollas", null, null, null, null, null, null, "+461446654495", null, "kkollasc", null },
                    { 15L, "a3a770a5-cfe8-47b2-9842-0620438be419", null, "kgarretd", null, null, null, null, "Krispin Garret", null, null, null, null, null, null, "+865153042620", null, "kgarretd", null },
                    { 16L, "67eca40d-b9b1-4fc8-9cc6-49b2fa770bd2", null, "gfyfielde", null, null, null, null, "Gavrielle Fyfield", null, null, null, null, null, null, "+75198286727", null, "gfyfielde", null },
                    { 17L, "c5df019c-86fc-421c-a21a-7b6b616c1170", null, "jarstingallf", null, null, null, null, "Jeth Arstingall", null, null, null, null, null, null, "+621458527921", null, "jarstingallf", null },
                    { 18L, "1b614202-8c1a-4514-af7b-697f7d28ec45", null, "eneedhamg", null, null, null, null, "Eydie Needham", null, null, null, null, null, null, "+621779856755", null, "eneedhamg", null },
                    { 19L, "e8d25102-d07d-4f11-9f86-b2b79d69db7c", null, "ksheekeyh", null, null, null, null, "Kristan Sheekey", null, null, null, null, null, null, "+9653471775504", null, "ksheekeyh", null },
                    { 20L, "d31378ea-d07e-4fe6-b16d-57b9f8d7ea5c", null, "sartoisi", null, null, null, null, "Sherill Artois", null, null, null, null, null, null, "+3583011442744", null, "sartoisi", null },
                    { 21L, "a2f81a56-16d2-45cf-a804-8b2c7190ebcc", null, "ccalderheadj", null, null, null, null, "Claiborne Calderhead", null, null, null, null, null, null, "+869192995247", null, "ccalderheadj", null },
                    { 22L, "67174e9f-431a-466e-a57c-6427067bfc69", null, "hcosgreavek", null, null, null, null, "Hildegaard Cosgreave", null, null, null, null, null, null, "+4203775600380", null, "hcosgreavek", null },
                    { 23L, "662c4660-0e4d-44ca-900c-0baef565c6e6", null, "rdarvillel", null, null, null, null, "Ricky Darville", null, null, null, null, null, null, "+338495201066", null, "rdarvillel", null },
                    { 24L, "6decce51-2744-42db-94e8-7294b113f9c7", null, "mtennisonm", null, null, null, null, "Monika Tennison", null, null, null, null, null, null, "+332641451872", null, "mtennisonm", null },
                    { 25L, "a4ef47c3-6294-4fd1-a655-f176f857413d", null, "bmabbottn", null, null, null, null, "Bill Mabbott", null, null, null, null, null, null, "+12255445110", null, "bmabbottn", null },
                    { 26L, "708c6e2e-d98a-4ecd-a2b1-7790bac1ff62", null, "dnovaceko", null, null, null, null, "Delly Novacek", null, null, null, null, null, null, "+74079528628", null, "dnovaceko", null },
                    { 27L, "2c41ec58-5a5b-4724-a111-ac8660eff8d6", null, "llimmingp", null, null, null, null, "Lorri Limming", null, null, null, null, null, null, "+74826471966", null, "llimmingp", null },
                    { 28L, "f0add835-acd5-4e6b-b50b-7956945a44ca", null, "kdablinq", null, null, null, null, "Kennett Dablin", null, null, null, null, null, null, "+817593503099", null, "kdablinq", null },
                    { 29L, "66fc10fd-e393-4f0a-84b0-98f3b5a3d143", null, "wbearwardr", null, null, null, null, "Wyn Bearward", null, null, null, null, null, null, "+862253395964", null, "wbearwardr", null },
                    { 30L, "490d3988-e765-4cd2-ac85-93f349ac7451", null, "ctozers", null, null, null, null, "Corrina Tozer", null, null, null, null, null, null, "+866096885340", null, "ctozers", null },
                    { 31L, "cf5b10cf-683a-4050-8ef3-7dd90dee43cc", null, "asedwortht", null, null, null, null, "Ailee Sedworth", null, null, null, null, null, null, "+624148528784", null, "asedwortht", null },
                    { 32L, "56c6f41b-3305-4444-8642-0cbf75e16fa9", null, "kdogetu", null, null, null, null, "Kile Doget", null, null, null, null, null, null, "+209302021246", null, "kdogetu", null },
                    { 33L, "f7355c55-1d35-4a22-8b9d-f1eae76a6d64", null, "emolinesv", null, null, null, null, "Ely Molines", null, null, null, null, null, null, "+572919176414", null, "emolinesv", null },
                    { 34L, "bba3514d-0def-46d0-b040-a0ea166de427", null, "dtomaellow", null, null, null, null, "Dav Tomaello", null, null, null, null, null, null, "+583514583817", null, "dtomaellow", null },
                    { 35L, "b539e698-e163-4256-9d8a-8b0914f4b562", null, "fguilliattx", null, null, null, null, "Francine Guilliatt", null, null, null, null, null, null, "+3879551917752", null, "fguilliattx", null },
                    { 36L, "24169c34-a24a-46f8-a725-932e6f2978bc", null, "ischmuhly", null, null, null, null, "Iormina Schmuhl", null, null, null, null, null, null, "+73856506944", null, "ischmuhly", null },
                    { 37L, "820477e9-5fb2-4706-85e2-bf83dfb4a343", null, "myurinovz", null, null, null, null, "Mattie Yurinov", null, null, null, null, null, null, "+558206025831", null, "myurinovz", null },
                    { 38L, "45fbd00f-0876-44aa-a600-c3bed051f081", null, "dmanske10", null, null, null, null, "Dietrich Manske", null, null, null, null, null, null, "+665614070148", null, "dmanske10", null },
                    { 39L, "6cda3a2f-7220-4937-9b87-785f49f07e5d", null, "gnewton11", null, null, null, null, "Gisella Newton", null, null, null, null, null, null, "+2517137960292", null, "gnewton11", null },
                    { 40L, "8a8a6fcd-d73d-4e1f-8e60-669e1bbc2e0d", null, "bhanning12", null, null, null, null, "Blaire Hanning", null, null, null, null, null, null, "+2341597846468", null, "bhanning12", null },
                    { 41L, "a56db660-2f77-4362-95ed-87db84c1d324", null, "jpashler13", null, null, null, null, "Jobey Pashler", null, null, null, null, null, null, "+624955697014", null, "jpashler13", null },
                    { 42L, "2ad6c356-cec4-4a53-b3d7-dd8bae7c22b8", null, "kwenban14", null, null, null, null, "Karalynn Wenban", null, null, null, null, null, null, "+396596795255", null, "kwenban14", null },
                    { 43L, "ebc07865-a3c0-41c5-aee6-d6159538212c", null, "mcreek15", null, null, null, null, "Mag Creek", null, null, null, null, null, null, "+864408259744", null, "mcreek15", null },
                    { 44L, "3434e104-0710-4df9-b827-10cfddbecb27", null, "rguillon16", null, null, null, null, "Raine Guillon", null, null, null, null, null, null, "+844512768207", null, "rguillon16", null },
                    { 45L, "800f6b1c-3b08-4711-b604-6e943ac4fa70", null, "npett17", null, null, null, null, "Neville Pett", null, null, null, null, null, null, "+866056653588", null, "npett17", null },
                    { 46L, "a8fd9551-d644-42ae-a2b9-a158c410295f", null, "tcamilletti18", null, null, null, null, "Trista Camilletti", null, null, null, null, null, null, "+3723479563194", null, "tcamilletti18", null },
                    { 47L, "6e122525-7fa5-4325-b688-af91c12283b6", null, "fhellyer19", null, null, null, null, "Florenza Hellyer", null, null, null, null, null, null, "+636301281210", null, "fhellyer19", null },
                    { 48L, "8bfc7072-d0c6-432d-85ca-97074d55b4ab", null, "bstanier1a", null, null, null, null, "Brynna Stanier", null, null, null, null, null, null, "+314662415301", null, "bstanier1a", null },
                    { 49L, "081a6808-340a-4e59-b8b5-4ef0f7aa7329", null, "fizzat1b", null, null, null, null, "Freida Izzat", null, null, null, null, null, null, "+4205768418539", null, "fizzat1b", null },
                    { 50L, "28278874-1884-481e-9793-81b9e94c215c", null, "fstanes1c", null, null, null, null, "Freddie Stanes", null, null, null, null, null, null, "+461437059452", null, "fstanes1c", null },
                    { 51L, "90a95bfb-284f-45a8-a7dd-3fcbf897adf0", null, "tplewman1d", null, null, null, null, "Trumann Plewman", null, null, null, null, null, null, "+861489084200", null, "tplewman1d", null }
                });

            migrationBuilder.InsertData(
                table: "Waitlists",
                columns: new[] { "Id", "AppUserId", "DateCreated", "LastModifiedDate", "Status" },
                values: new object[,]
                {
                    { 1L, "f3ed2dcd-fbb3-4545-85ca-4709c0624818", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 2L, "31c1d68b-c465-4883-8387-9d9cacac22f0", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 3L, "541fd999-f49c-4bd9-a779-78001287765f", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 4L, "c3b94c40-d5c3-45d9-b6fb-6035a05b1daf", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 5L, "3d610054-1ffb-48ae-9198-94d62c1e428e", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 6L, "51004c20-8451-40af-92a7-86d6ce8bc432", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 7L, "9c46ab79-52e6-4c40-ada0-09653f370f3b", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 8L, "3a94b9e9-dbae-4bbb-a704-22db0e7e416d", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 9L, "9eedbdcb-8be5-409a-97e5-877123342df9", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 10L, "fc3d628c-963e-4038-9ce4-60df84e978a4", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Groups_DivisionId",
                table: "Groups",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_ContestId",
                table: "Questions",
                column: "ContestId");

            migrationBuilder.CreateIndex(
                name: "IX_Standings_ContestId",
                table: "Standings",
                column: "ContestId");

            migrationBuilder.CreateIndex(
                name: "IX_Standings_UserId",
                table: "Standings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Steps_Id_Order",
                table: "Steps",
                columns: new[] { "Id", "Order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Steps_Order",
                table: "Steps",
                column: "Order",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Submissions_ContestId",
                table: "Submissions",
                column: "ContestId");

            migrationBuilder.CreateIndex(
                name: "IX_Submissions_QuestionId",
                table: "Submissions",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_SubSteps_MainStepId",
                table: "SubSteps",
                column: "MainStepId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_AppUserId",
                table: "UserProfiles",
                column: "AppUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_AvatarUploadedFileId",
                table: "UserProfiles",
                column: "AvatarUploadedFileId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_CvUploadedFileId",
                table: "UserProfiles",
                column: "CvUploadedFileId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_GroupId",
                table: "UserProfiles",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Waitlists_AppUserId",
                table: "Waitlists",
                column: "AppUserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Applications");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Standings");

            migrationBuilder.DropTable(
                name: "Submissions");

            migrationBuilder.DropTable(
                name: "SubSteps");

            migrationBuilder.DropTable(
                name: "UserProfiles");

            migrationBuilder.DropTable(
                name: "Waitlists");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Steps");

            migrationBuilder.DropTable(
                name: "Files");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Contests");

            migrationBuilder.DropTable(
                name: "Divisions");
        }
    }
}

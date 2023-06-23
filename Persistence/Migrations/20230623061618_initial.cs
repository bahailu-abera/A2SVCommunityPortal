using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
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
                name: "Blogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blogs", x => x.Id);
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
                    AppUserId = table.Column<string>(type: "text", nullable: false),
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
                        name: "FK_Submissions_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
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
<<<<<<<< HEAD:Persistence/Migrations/20230623061618_initial.cs
                    { "081a6808-340a-4e59-b8b5-4ef0f7aa7329", 0, "95e85ba9-8148-47b7-a379-73ec620fdf1f", "fizzat1b@jimdo.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEMALPnM33h5c4xBtHmpjeTio1o/W+ctUtJT/xxE9aLoLhc/29owsvIPhxidAxgq3oA==", null, false, "ea0a3d80-c3bc-4e82-aa7e-8323cac2bcb2", false, "fizzat1b@jimdo.com" },
                    { "1b614202-8c1a-4514-af7b-697f7d28ec45", 0, "f44fc2c0-7f9c-44dd-bcf9-c59743f69a1e", "eneedhamg@meetup.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEP/VDrSomzKDrKVhOg3ZjZQLqREz5Ong01OD6M7zdkh718MdbHqkxnkI+V7e8mxMUg==", null, false, "545c7d19-dff2-4e5d-beb8-28d1c238bb9e", false, "eneedhamg@meetup.com" },
                    { "24169c34-a24a-46f8-a725-932e6f2978bc", 0, "7e6463ed-081d-44ec-abea-41a75264d898", "ischmuhly@ibm.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEM26S1VLlkH1tWTDfSUJd2BGk51qcRTj7U3UMzQA45AIOUPy4fJ0x1pSi9q15FOizw==", null, false, "246b2489-4782-45c9-8d52-03e2c40dc961", false, "ischmuhly@ibm.com" },
                    { "28278874-1884-481e-9793-81b9e94c215c", 0, "bd0e6e5b-9b6b-46c9-b2e4-28bd886dd26b", "fstanes1c@hubpages.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEOz6XynwqSYrPYgjuvwabbUgGLA2XWgFea1l80lKfxgxVyVvzYG8V2IcT87mvBDBIQ==", null, false, "be367afc-f7fb-4161-9232-16d5afe3a02e", false, "fstanes1c@hubpages.com" },
                    { "2ad6c356-cec4-4a53-b3d7-dd8bae7c22b8", 0, "1f9840fc-680a-4195-a9a8-55dd14ea6560", "kwenban14@earthlink.net", true, false, null, null, null, "AQAAAAIAAYagAAAAEC07s6YuXatQ4I+8yktdSaV8gXHU44b2gPyaLDe6m0SiQCeetcnc7rX0wd1uCRWMuA==", null, false, "2e0e4d4d-698c-4e32-a93d-e8168a9677ea", false, "kwenban14@earthlink.net" },
                    { "2c41ec58-5a5b-4724-a111-ac8660eff8d6", 0, "9c9c321a-d298-4197-90f6-58f4a951ac73", "llimmingp@imgur.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEDjxJxu2FDMiMx1U1lkbyOdxFyiINrfAqFRvDfeN8p9suXbTgT0rncJ8HeUDciTS/w==", null, false, "32c440c3-4d9d-44a2-8e7b-4b549e48d38b", false, "llimmingp@imgur.com" },
                    { "31c1d68b-c465-4883-8387-9d9cacac22f0", 0, "84d1270c-11e2-42c9-b210-90e6dd2ecf2e", "jringham1@skyrock.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEK533eMocF0ernqlfYdZFFK5InZFDHLPjNOMDhHzuABYCiKzGkwG2JzZBzZWTWMw4A==", null, false, "b718104d-8ab7-4c28-82d8-2742f3a2c459", false, "jringham1@skyrock.com" },
                    { "3434e104-0710-4df9-b827-10cfddbecb27", 0, "d64e4718-9d9a-4022-b60f-7b7abb3bbaff", "rguillon16@indiatimes.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEJ/wT9hV23fyACfdFapU4pwMWrlKy7avyxceVoAv+vSf88xeYZHaDacCj5oOQGViMQ==", null, false, "4f7524bb-b304-42ac-af67-13067eb7b400", false, "rguillon16@indiatimes.com" },
                    { "3a94b9e9-dbae-4bbb-a704-22db0e7e416d", 0, "b5c39319-7e7c-4b94-8444-dd1c5aff17c4", "cdeakins7@slashdot.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEDz+y+DzNloaIIL6zxyT22pxNplbqHI5RQDk2KQtjbKSGe9G08+kHgNRutOTeA63iQ==", null, false, "c3f6736b-f86d-453d-b6b5-c5c26d709c7d", false, "cdeakins7@slashdot.org" },
                    { "3d610054-1ffb-48ae-9198-94d62c1e428e", 0, "03f744d8-dd99-4c6e-ba58-1986c4ee9e5a", "vsimpkin4@elpais.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEKxvLgQC6Rhm5Cy1nQdRYTNPIsSrPFdn6WiqHJqBwBm4q3bJepJ5XCpCAOtujXc1Jw==", null, false, "7e6324b9-c1f8-442d-a401-70845786121a", false, "vsimpkin4@elpais.com" },
                    { "45fbd00f-0876-44aa-a600-c3bed051f081", 0, "b32d1f33-0d42-4eb4-8c90-9665589828eb", "dmanske10@prnewswire.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEB1s4huykdiuPPXFTzYzSvipRRREpFFinwfFXsfNBYBj7x50Fo8h1gS2BNixSU2eTQ==", null, false, "70678245-f293-4ec9-83e7-54330d66c5c0", false, "dmanske10@prnewswire.com" },
                    { "490d3988-e765-4cd2-ac85-93f349ac7451", 0, "d3f818fd-52b7-4fd5-b311-6f4d2822ad59", "ctozers@engadget.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEPGKYKEBwb+XVlPryuB6gKkczLN3z8RQ6j9gtGbx7vbTowK+glpEyU6Ir4kn71m9jw==", null, false, "787167b4-cee1-433c-8228-2be327a097c8", false, "ctozers@engadget.com" },
                    { "51004c20-8451-40af-92a7-86d6ce8bc432", 0, "940c02fc-faa8-44c9-8091-ee8dfd4bffb9", "kcarrington5@163.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEB3W3/VLLLNNrxPG4lLO1H89JaI2MuwBFFjexXREHriuusGtLvrlVSXkfdgzMIRebw==", null, false, "06f3a1b4-0782-46f9-a32a-9bcb1c8cd061", false, "kcarrington5@163.com" },
                    { "541fd999-f49c-4bd9-a779-78001287765f", 0, "eef861e6-5dee-4e3b-934f-da1247dced4e", "jsmales2@webeden.co.uk", true, false, null, null, null, "AQAAAAIAAYagAAAAEGQnIqJCLvlmSPAXXCjnuwdS14nCQI5jvY3dBO58vflZg7fZFmsaqYQZonyxBbazAQ==", null, false, "12767c3a-c11e-4298-bb1c-d27298240432", false, "jsmales2@webeden.co.uk" },
                    { "56c6f41b-3305-4444-8642-0cbf75e16fa9", 0, "d0d7d0d5-92b8-4054-8e8f-8001a14b3ccc", "kdogetu@bbc.co.uk", true, false, null, null, null, "AQAAAAIAAYagAAAAEIYw4m8iOgZynkmp97SONyok0t2X3bQIN/fM8/O6KPzquaKclWDBWoSyRhPQyt5KqQ==", null, false, "35512c2b-bf53-4500-9ea5-315e7ce6b724", false, "kdogetu@bbc.co.uk" },
                    { "662c4660-0e4d-44ca-900c-0baef565c6e6", 0, "02cd59c1-6c59-4d6b-b564-5558797abfe4", "rdarvillel@theatlantic.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEB3gsTt+RCXeeeGpVdks1vv8lknrRUDJS8RsjM3e7fFrEnEBVk5QZNmZX2QgaRsBAg==", null, false, "7ebffa5b-ece5-4c56-9b55-599895dc321a", false, "rdarvillel@theatlantic.com" },
                    { "66fc10fd-e393-4f0a-84b0-98f3b5a3d143", 0, "7b4baf24-e93d-415b-9f93-17960e0ffdfa", "wbearwardr@comsenz.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEBXmUYYuJ8K1umcqPt18WzIbAykTWdeeIvNTXacj/GvxSfG4fbRuZ0d9xWXfR43MFQ==", null, false, "30652abb-1427-416b-8c44-77e6acb10589", false, "wbearwardr@comsenz.com" },
                    { "67174e9f-431a-466e-a57c-6427067bfc69", 0, "6e7552f4-43fb-4561-a5b7-7b8a1792cdb8", "hcosgreavek@over-blog.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEBEdI2hlb8NvJFx50OzexLvjxMx19hhK6HAQf7xzeq3mxv8tCywly4Ai+ZHtIRyn5g==", null, false, "77d7259f-d0e3-4ab6-bbb6-41d5efc0f367", false, "hcosgreavek@over-blog.com" },
                    { "67eca40d-b9b1-4fc8-9cc6-49b2fa770bd2", 0, "e831c474-bc33-4b28-9b16-07a9df118ae6", "gfyfielde@cafepress.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEBbyTAdOmbYRlgLzKyRXtAKeAnZVZ+BEqG5+c3UjStnav+awYTrZBuAZVmtRA7cFJw==", null, false, "2fa34a16-fc3a-4e84-9066-cc4c2dfa600a", false, "gfyfielde@cafepress.com" },
                    { "6a0d3ebc-ca9b-4582-bbba-8734d0223b41", 0, "7b20a5f2-71e1-413c-b7f6-8047d62ea457", "gklugeb@microsoft.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEEPDFtdpJXxJD6N/D48lTWMl2ksLzVM6N4OH+4Tx1hldcDIecrxa/BK0fyYCiPIapQ==", null, false, "6fdc9486-9874-47da-bf5f-cb3e8f5f0430", false, "gklugeb@microsoft.com" },
                    { "6cda3a2f-7220-4937-9b87-785f49f07e5d", 0, "7393996c-0e4a-4295-919a-cffb19f3d24c", "gnewton11@samsung.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEHNLe3N7sfpPbFhI8rkWDjwIwecBuDiR90btj2LBNbFNEUgfuFCWuncktPG92Z40OQ==", null, false, "481d5eb8-f4e2-4e08-beb5-e04b6a4698fa", false, "gnewton11@samsung.com" },
                    { "6decce51-2744-42db-94e8-7294b113f9c7", 0, "359c4337-cb33-4baf-a761-3235a8b71078", "mtennisonm@ezinearticles.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEKtcmagI1NN5oaYGOma3yyjcGseriMVhbClGBlr3iQP4+0ioVDSGO48YhdCL6I4HDA==", null, false, "b80ae7df-d349-44fb-9ec3-98cef5255d8f", false, "mtennisonm@ezinearticles.com" },
                    { "6e122525-7fa5-4325-b688-af91c12283b6", 0, "ccb95975-aebe-4aad-9d0f-9c5e3f1c9ffd", "fhellyer19@quantcast.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEEE2foFNYZYRRbu/OKMn6Xi6LJ7v+XXkNy0Veb+usnWy4Ry5M1Bgt8Sd36ORDQbmSw==", null, false, "83737e61-ed93-4777-b732-ef17d6e5a5cc", false, "fhellyer19@quantcast.com" },
                    { "708c6e2e-d98a-4ecd-a2b1-7790bac1ff62", 0, "67b697f5-b38e-4323-bd11-a9aaedfe784a", "dnovaceko@bizjournals.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEOqCSOzEtlJmWXFNUraewQKfehb2pDOUYI8Rni4ErL4JyPCBJ7h5V6wwbPABn1J5QA==", null, false, "174f7dd5-0c17-49c5-9075-bf9b6f6e4d4e", false, "dnovaceko@bizjournals.com" },
                    { "7f8e50b6-02dd-4a82-bdc2-87432466460c", 0, "8a04dc6b-420e-4568-a586-d89412df0cad", "emcavina@google.nl", true, false, null, null, null, "AQAAAAIAAYagAAAAEBVXu2aaDEVGHW9hYBTHXCQAadmpE2M07qFOYaMa1JqxKkJJaq1TRDgDETVVGNEEKw==", null, false, "b4ff2164-0953-436b-82f2-3ac879ee7a3f", false, "emcavina@google.nl" },
                    { "800f6b1c-3b08-4711-b604-6e943ac4fa70", 0, "2c5df00e-2d49-4703-acd3-7bd4d967c402", "npett17@kickstarter.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEMhYZ/HqsV9ulnFvXTWgBg71FYBoQZVWutDArJsO9kdnN1x/mOGMJMqrlRQotlSa2Q==", null, false, "0a4e097c-889e-49e1-9f63-f839a1035a04", false, "npett17@kickstarter.com" },
                    { "820477e9-5fb2-4706-85e2-bf83dfb4a343", 0, "3c18c76a-e92a-49b3-bf50-78bfb45b0801", "myurinovz@lulu.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEDz5gVJ0kNAcghj4yYaDAl2m9w3ilmcTt4ubLMTfZI3i0dcotk7lmUfaCxRcPYrUcA==", null, false, "159521c2-23de-4dbf-aba9-297794546b2f", false, "myurinovz@lulu.com" },
                    { "8a8a6fcd-d73d-4e1f-8e60-669e1bbc2e0d", 0, "b40baee1-051d-46c4-ab12-0c966c1385a8", "bhanning12@washington.edu", true, false, null, null, null, "AQAAAAIAAYagAAAAEBm17CTa8l4n4J1Wu/j7sIKxiksJREIzG/PZsSz8nD0DPaHefOCdNR0Wc2M0dfQdow==", null, false, "a58d1c68-5b92-4f01-a474-0b12ef0c3dfa", false, "bhanning12@washington.edu" },
                    { "8bfc7072-d0c6-432d-85ca-97074d55b4ab", 0, "2708b72d-e148-4dca-9535-a15c23ecf7b3", "bstanier1a@archive.org", true, false, null, null, null, "AQAAAAIAAYagAAAAECImhfrTwf22lEqXaOH1REbprEshXHCIJvQmAGkDt10/6AMyvSsZZ+YkH2DueAISnw==", null, false, "4e561f28-72b6-49e9-ab73-298bd8ff1cce", false, "bstanier1a@archive.org" },
                    { "90a95bfb-284f-45a8-a7dd-3fcbf897adf0", 0, "1022f695-fb45-4fab-9660-c5ef42807b87", "tplewman1d@cpanel.net", true, false, null, null, null, "AQAAAAIAAYagAAAAELOh3z8YuvwcYHSZM/JaaXwnql2qPdQkqXREwI+fOkJsOf75AdN7MFpR3+Nv1NkapA==", null, false, "6793cdb7-e55c-412a-b57a-e4c46d44d239", false, "tplewman1d@cpanel.net" },
                    { "9ab0426b-6314-44fc-8fdc-1b953ab97ce9", 0, "502f6c5b-1a01-45ca-b115-a90afd81970b", "kkollasc@ucsd.edu", true, false, null, null, null, "AQAAAAIAAYagAAAAEPIDJOVQQ6gEN7U3XHUwbd/XEjFqwDtWlQBrHDDfsHm3bgVE3DQppG638SL3kY4opQ==", null, false, "6a238497-7af1-4579-8b4d-72ba4690d704", false, "kkollasc@ucsd.edu" },
                    { "9c46ab79-52e6-4c40-ada0-09653f370f3b", 0, "608d4375-ba56-4b71-a37b-a4361e5f5b10", "dspere6@artisteer.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEBS7LX7WDPv+7hcWkr+qzOntCdDyu7Q2tGzr4AC8ld6utoo5DXr4uJEKNxjs3W9UvA==", null, false, "e12e1249-2398-4963-8721-dd54de923e06", false, "dspere6@artisteer.com" },
                    { "9eedbdcb-8be5-409a-97e5-877123342df9", 0, "e696713d-74c7-4996-a924-46582fa42ead", "lloney8@istockphoto.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEG9kWbCQOp7FcZ1+zPwIwuf2RTBVtLLHEWvlLE2IqzJY+dPmwh0KGOl+/b1bWfcSsg==", null, false, "9a26f5c1-c6ce-47fd-89c3-1d00f37022f0", false, "lloney8@istockphoto.com" },
                    { "a2f81a56-16d2-45cf-a804-8b2c7190ebcc", 0, "659b1167-0582-4f9c-a96e-48fc51311513", "ccalderheadj@wikia.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEGXmZK0yFUGo/FlRzi1TnqSN2VluwHWgtoFaEyLGlC8xqhqzLvqCQMVRCRHjtCcwWQ==", null, false, "04462981-4d3c-4d98-955f-8e079ccb3d1b", false, "ccalderheadj@wikia.com" },
                    { "a3a770a5-cfe8-47b2-9842-0620438be419", 0, "ab2df0a1-8616-4689-a399-2945fdd357fd", "kgarretd@gnu.org", true, false, null, null, null, "AQAAAAIAAYagAAAAELq4pL6Oa5Mb/t77GyAK7iPjno/BnY+rXoTCQb/fcbM/vVeucVQYL2DWirkdPY9fMA==", null, false, "fa72e8c2-79b2-425b-a2d0-d04fe7fdfa4c", false, "kgarretd@gnu.org" },
                    { "a4ef47c3-6294-4fd1-a655-f176f857413d", 0, "74d899ac-ea94-4d09-95f0-6e5552629de8", "bmabbottn@sfgate.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEJKY6n4VfNXvOVaVNCJ4asgc0La+YdCx2I0vQVhDFtbqX+VRT/HecaAHbKItwjQvmQ==", null, false, "a362799e-90c3-4af3-a6ea-6d6b380acd63", false, "bmabbottn@sfgate.com" },
                    { "a56db660-2f77-4362-95ed-87db84c1d324", 0, "5712aabe-5076-4965-bd1f-85d4289f33aa", "jpashler13@mozilla.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEOGWc7iMarDdEobyKinS/Dhlr6Gqw4SKQAsrEjJFmiIR1gQAVM1Xe8dW+V9Y4xD6IA==", null, false, "3a175ae7-b273-45a2-8c0c-678fc64baeca", false, "jpashler13@mozilla.org" },
                    { "a8fd9551-d644-42ae-a2b9-a158c410295f", 0, "283169ca-6de9-4488-80d0-0a8123231226", "tcamilletti18@addtoany.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEOc6R1T7p/4KzXihUp9M9DTE5ZhyWtXGoinGuBrs9RBwFbGwSfGSukFhk3qeBaA+rg==", null, false, "20844782-c86b-49c9-a183-0d755c6e3b44", false, "tcamilletti18@addtoany.com" },
                    { "b539e698-e163-4256-9d8a-8b0914f4b562", 0, "2324be3d-244e-40b0-8549-e168e6f9d790", "fguilliattx@businessweek.com", true, false, null, null, null, "AQAAAAIAAYagAAAAED+BJVMhzAiPWSS0NiMu0huC+eS5FHjIE1T8Qe3usiR6Te+qmzUamoSuALkY2Lk7cQ==", null, false, "985ddc19-3994-44d1-b81e-2ce2a5125782", false, "fguilliattx@businessweek.com" },
                    { "bba3514d-0def-46d0-b040-a0ea166de427", 0, "054144a9-66dc-4d21-b88b-61bbdb1626cc", "dtomaellow@statcounter.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEKO8/DrcSNLhasjY0EkwVtQKumlmCHVuWq6+wRreSA6FvBXsW22cE1bJodEaWWgDEw==", null, false, "a15c85d7-b260-4f82-8948-d60a4d29abae", false, "dtomaellow@statcounter.com" },
                    { "c3b94c40-d5c3-45d9-b6fb-6035a05b1daf", 0, "b40cdc1f-033c-414f-ad49-718c87d9d450", "hwitt3@creativecommons.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEFRun75hGIzpjqBWE0QA5nXw3jWpExZkB56hHSs72rV7Ujz0OlTV/4g7iQgc8eWVrg==", null, false, "6d251543-3cc3-4386-b5f1-1a933b01f350", false, "hwitt3@creativecommons.org" },
                    { "c5df019c-86fc-421c-a21a-7b6b616c1170", 0, "df4cc743-cec3-4c85-b8fd-cff7d6a6cb91", "jarstingallf@mediafire.com", true, false, null, null, null, "AQAAAAIAAYagAAAAECxQZ7FSappeWCKg4OceXO7SIgNGW40ZDmJG2O6BXjcP0ANXBdp173Rtw0+kIiwutA==", null, false, "ee245067-bf13-4325-9503-6fadc1e6cb71", false, "jarstingallf@mediafire.com" },
                    { "cf5b10cf-683a-4050-8ef3-7dd90dee43cc", 0, "52cc7330-d5c3-4b77-b0bc-78cf73c8b7ae", "asedwortht@phoca.cz", true, false, null, null, null, "AQAAAAIAAYagAAAAEM2UyzAOB+HVBFzsEgh/8D20tuLmpoepML9P5yp0roszOYP+/YFZzIwwaFUWmqRfiw==", null, false, "c531551c-cc29-4066-a7b8-765f17d71665", false, "asedwortht@phoca.cz" },
                    { "d31378ea-d07e-4fe6-b16d-57b9f8d7ea5c", 0, "39dd02aa-7b14-4fca-b0ff-1e7a506f99ee", "sartoisi@about.me", true, false, null, null, null, "AQAAAAIAAYagAAAAEFVoXlU3P/vzBwsbtLfYxpfz7QUHPcOrmnon6/MTnlpof2kfFzVpqvUIBGyAL3dlGg==", null, false, "42ef21bd-0c73-4793-8342-eab6c393ac68", false, "sartoisi@about.me" },
                    { "e6c52d57-24b6-4524-be10-eb7bce4d3217", 0, "47ebb9df-94f4-4e54-bd6c-ea55033700da", "admin@localhost.com", true, false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEAXkCNyvUyVm/ihE57jfo4MC50hVWKSFrCa/JjiibYyMrZ24IvRfnqffEwAFawUIGg==", null, false, "4711001f-3523-4606-afeb-714714ff7bc9", false, "admin@localhost.com" },
                    { "e8d25102-d07d-4f11-9f86-b2b79d69db7c", 0, "44acad11-172a-4280-89c2-925d85761f79", "ksheekeyh@dot.gov", true, false, null, null, null, "AQAAAAIAAYagAAAAEPWoiRcq54sOTsj7KPouAsDm5pb6LgbCw7N7Zlx63v9iOxVxLD0cqXKzzXYivBa7GQ==", null, false, "a13410c7-3383-4e5e-b429-9bf6c5f6803d", false, "ksheekeyh@dot.gov" },
                    { "ebc07865-a3c0-41c5-aee6-d6159538212c", 0, "56711ac5-a510-4cc5-949f-547d36fa334f", "mcreek15@cpanel.net", true, false, null, null, null, "AQAAAAIAAYagAAAAEB8xVI8dIr7qnkehLC4isaXEesg8jL/7Ol4UhDc+oAzoaGRyl9vJYyJsphFu575wFw==", null, false, "81d65df9-dfe5-47e2-a6fa-4dae2875bcb5", false, "mcreek15@cpanel.net" },
                    { "f0add835-acd5-4e6b-b50b-7956945a44ca", 0, "e573e923-d136-463e-863d-9ca5252edcde", "kdablinq@wikia.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEN1bdDkC7uQnkg9JHaK0bzWy/VkqKnjSTQH9CEq6pzytmqqoqCOr5MNibLqZL7mycA==", null, false, "042135bb-91b0-4ced-9707-422208bdcf5a", false, "kdablinq@wikia.com" },
                    { "f3ed2dcd-fbb3-4545-85ca-4709c0624818", 0, "f8114286-3532-4ba0-9d88-54bf497611cd", "jmyrick0@edublogs.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEEDqQdOk+WmtoKUtECMbQmzkTkyAIqMNeQ8lGyyitPfJLarALHVgkn6ZOJLU6E+Ocg==", null, false, "5f5be510-11c5-4a7a-b88a-46100b5a0634", false, "jmyrick0@edublogs.org" },
                    { "f7355c55-1d35-4a22-8b9d-f1eae76a6d64", 0, "36022b60-1d6a-4794-bdda-7295133d1a57", "emolinesv@stanford.edu", true, false, null, null, null, "AQAAAAIAAYagAAAAEGUW8v3ZH9nh9bMN4V2kU0rNE/GDoDM02PLJh4aJ/mc1U/0vtLe77cSLz95OeW7b9g==", null, false, "44a50b24-069d-4e2d-af14-9be200598ebd", false, "emolinesv@stanford.edu" },
                    { "fc3d628c-963e-4038-9ce4-60df84e978a4", 0, "886aab67-4ac0-49c5-aa68-c1840200c0d0", "pmanuelli9@samsung.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEMTAOlSMoCmhbGzoYzcuBVvg53Pl6QxsbFCVV/t29re6dIEjInimp0t/PzwKkyVuag==", null, false, "6807b51b-eb45-4024-9772-20ea4658f7ae", false, "pmanuelli9@samsung.com" }
========
                    { "081a6808-340a-4e59-b8b5-4ef0f7aa7329", 0, "6ce70387-be53-4ae6-8d2d-1f16e0e277d5", "fizzat1b@jimdo.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEIerrQGXHsvxoraSp+h7st99h9fsv3coN6uHcGOHkzm9EWULQykBTo9YXjCOi/61bg==", null, false, "fcb1c8e1-55c2-40e4-8ba5-99247b047fa9", false, "fizzat1b@jimdo.com" },
                    { "1b614202-8c1a-4514-af7b-697f7d28ec45", 0, "fb96cd25-7258-4864-8f4d-e872724fd9d7", "eneedhamg@meetup.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEHWOuAobx1qvmvWfYia86wl5thWb9bRP/pmq5BTha+kehrLRK7tj9/svb6xAvc8z2A==", null, false, "49c5dfa6-184c-43bf-9962-7007d1202a48", false, "eneedhamg@meetup.com" },
                    { "24169c34-a24a-46f8-a725-932e6f2978bc", 0, "44ca7839-4188-43c0-9752-6ccf3cef2065", "ischmuhly@ibm.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEFRRSoIGC66HuNWJFhI81XT+AR8dpbLQFR1rZYLv2pLIUu5z7rp9ZkB2wMAVkNs+VA==", null, false, "afb1f9c0-3c30-438e-aff6-8999d2d53033", false, "ischmuhly@ibm.com" },
                    { "28278874-1884-481e-9793-81b9e94c215c", 0, "092e9000-3322-4033-abbe-10dbb0651cfa", "fstanes1c@hubpages.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEKw/SMHLK1izULKLnVmbWsSdvuYFJfby0O+IrOEoOvSyfHi/NF7dMOgOTB6bxyzYXg==", null, false, "4e1b008e-2d64-4240-8172-a49cb0fe0aa1", false, "fstanes1c@hubpages.com" },
                    { "2ad6c356-cec4-4a53-b3d7-dd8bae7c22b8", 0, "7fadac85-9cd5-4c16-bf69-cb079a94e8aa", "kwenban14@earthlink.net", true, false, null, null, null, "AQAAAAIAAYagAAAAEBSF66hH+GfhrsZ8a0+1XDw9HQvjQYlewymFOtEUNp0u4ExkLiSGq6n1zxkJSGLGdw==", null, false, "82bf91a5-ba1f-4a33-8df8-3d99b514384d", false, "kwenban14@earthlink.net" },
                    { "2c41ec58-5a5b-4724-a111-ac8660eff8d6", 0, "30149193-4f5b-42fd-8554-efa6b29ddcde", "llimmingp@imgur.com", true, false, null, null, null, "AQAAAAIAAYagAAAAENW9DDS0plq5J0C+Ci13necaSlElJVNbyAyl3wNiv9NqyaNh2zv2oiNEc1y4DfdcZw==", null, false, "6dd030ab-43ac-428b-81d5-d751e5585828", false, "llimmingp@imgur.com" },
                    { "31c1d68b-c465-4883-8387-9d9cacac22f0", 0, "2e65d721-46bb-48fc-a3db-74058d2a7832", "jringham1@skyrock.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEAn08gfZwTFpJPD8Hti1C11yUMOpQdb/95QrZbLGOa9Jza5I6ALzUbOhKA0yH5+GiQ==", null, false, "bd6f9ed0-d72e-426f-b96a-d9f84b4f174a", false, "jringham1@skyrock.com" },
                    { "3434e104-0710-4df9-b827-10cfddbecb27", 0, "19b2c8b7-5f8a-46b1-974f-7864b43c9c5d", "rguillon16@indiatimes.com", true, false, null, null, null, "AQAAAAIAAYagAAAAECPBuq2jyxhZABRPis03Ef08qvB5gfCkljmeAaZ3vl9b8hvR9eno63Rt9yVzqvSiig==", null, false, "eacb315f-274b-46a9-b6f9-b156e6ccf220", false, "rguillon16@indiatimes.com" },
                    { "3a94b9e9-dbae-4bbb-a704-22db0e7e416d", 0, "a9019b70-40e3-4f8b-9eea-88ae5077aaff", "cdeakins7@slashdot.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEBl79PSN3LL/xpoTfpeazavrxUzxu9LcT0EA2zk4o4D3rtvsuL84ibfZ3RowabmiAw==", null, false, "a11086be-7d5d-4edc-a5eb-239cfb4d895e", false, "cdeakins7@slashdot.org" },
                    { "3d610054-1ffb-48ae-9198-94d62c1e428e", 0, "d3b30e21-5648-4245-8996-687a0679d685", "vsimpkin4@elpais.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEOVcrbon3TnbTiG/qV1Yx9HbZGILS83uurt8weORcZnX1Wvj2AC4aetA1fWl0yvgKw==", null, false, "4a2b8c37-0afe-4c21-b41f-650fb454f350", false, "vsimpkin4@elpais.com" },
                    { "45fbd00f-0876-44aa-a600-c3bed051f081", 0, "c2c86af9-b21d-4a36-a286-b6ff8a4ede23", "dmanske10@prnewswire.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEDWwt35RtHYe4cEpg/BtwY9UIRCItPGyQkai+2goya4Hyrd5GL64+jVyQUs9yN/rXQ==", null, false, "501f06de-8e56-4e42-942c-d9eb600b3ae9", false, "dmanske10@prnewswire.com" },
                    { "490d3988-e765-4cd2-ac85-93f349ac7451", 0, "0c8e7bf3-aa80-43c6-87ef-60e4bdb4880b", "ctozers@engadget.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEOH6sZCf59FDKadjdFDgF3vyhpNrpxO0mBWoz63dTRT4nZ7RuzSD/tyJOpx1p+pyfg==", null, false, "9ae582ab-1a6a-40bf-86f8-8436e4c8ea60", false, "ctozers@engadget.com" },
                    { "51004c20-8451-40af-92a7-86d6ce8bc432", 0, "8596e336-bc27-4ee3-9581-031d6a58020d", "kcarrington5@163.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEAQqYMT2GN3Dfa0yd6OkbTmC25mUgpebAp77tdJ+lHbSBOvYnA2QuyB9YBHeZppUrA==", null, false, "9d80e961-fd6d-4d9e-88cb-8094fc7eb30d", false, "kcarrington5@163.com" },
                    { "541fd999-f49c-4bd9-a779-78001287765f", 0, "7fe4eecf-1d94-4adc-a90f-926c15320ce1", "jsmales2@webeden.co.uk", true, false, null, null, null, "AQAAAAIAAYagAAAAEFAtn/j4K2luxd1NI6ilhMT1WbAZrJj0luSiUjthz9jPCyqbRD2iyLig7cHiTkvSig==", null, false, "d24c2a08-6cdb-48da-b026-7ab1ede86ada", false, "jsmales2@webeden.co.uk" },
                    { "56c6f41b-3305-4444-8642-0cbf75e16fa9", 0, "c4db6e06-47b9-4dd2-9c7e-7f5a77d4e5a5", "kdogetu@bbc.co.uk", true, false, null, null, null, "AQAAAAIAAYagAAAAEH+pSQtuIjkVkJZLv7T7ETYSzXppe83hKDxkjX4WqW/7CUh9JAThkX/2CbYzATth3Q==", null, false, "42ac7bdd-1619-475a-92f1-96837a6b77d5", false, "kdogetu@bbc.co.uk" },
                    { "662c4660-0e4d-44ca-900c-0baef565c6e6", 0, "7889df0c-42c4-409a-867d-d177211638f8", "rdarvillel@theatlantic.com", true, false, null, null, null, "AQAAAAIAAYagAAAAENPUACen54OzC5byqlwkGOXDO8L1vY6NZsZr+Q1vKx58BnzvXao+8cFHJnsEacQq+g==", null, false, "c229c194-e2e5-4e16-9977-5298d6e6eef1", false, "rdarvillel@theatlantic.com" },
                    { "66fc10fd-e393-4f0a-84b0-98f3b5a3d143", 0, "fad4b198-f88a-4c49-a01b-0ad1d3a09c80", "wbearwardr@comsenz.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEJ3o0Fpfdf4TgQ2RL7HX86JM00oKM7kWGGitZFfFz8axeFh83tw9/+R7eYpQ8BQrRQ==", null, false, "7ea72583-cbce-44a0-b67e-bbc47bcca07f", false, "wbearwardr@comsenz.com" },
                    { "67174e9f-431a-466e-a57c-6427067bfc69", 0, "e3b5b798-8df5-438d-8d71-5ecaf8ffa839", "hcosgreavek@over-blog.com", true, false, null, null, null, "AQAAAAIAAYagAAAAELIWPqKOIb5MzdCtYhrEuI4GEsPxofYF1MGt6ZxdCMLFg3c5U++bGGuG3q/6ZaFkLQ==", null, false, "e0161bb0-ebd4-42c3-ba56-146281742df8", false, "hcosgreavek@over-blog.com" },
                    { "67eca40d-b9b1-4fc8-9cc6-49b2fa770bd2", 0, "0c93fdc0-2780-4b7f-a31b-61bf6fc2e216", "gfyfielde@cafepress.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEF94bBm7H0rOG3esL/1jsLDyBwGCsSu8unTO1s3Yfk+GJ0M4+URIZaElAhlYbRKazQ==", null, false, "eb6e2e83-4b2a-4622-9702-410b3b8f618e", false, "gfyfielde@cafepress.com" },
                    { "6a0d3ebc-ca9b-4582-bbba-8734d0223b41", 0, "7902a30b-72d3-4156-b088-57e71c99281c", "gklugeb@microsoft.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEOX8RjXSI1iTn62cGJ4JvoBL9zRyuzVORyzLR0t40ej2mWnJ3Fx1ZeLNvQJdPuiuQQ==", null, false, "32306ecb-f351-48e5-bf36-0d7320742e63", false, "gklugeb@microsoft.com" },
                    { "6cda3a2f-7220-4937-9b87-785f49f07e5d", 0, "ad627aa9-b67c-4cca-aedf-cd3f7c3ecf73", "gnewton11@samsung.com", true, false, null, null, null, "AQAAAAIAAYagAAAAECe1ASLypp3jIKFeTg5KAqSC6xn4XDm6a9bg87MhjBBMxIOgms5XcBvIZTuAWcw7nQ==", null, false, "ba2eee3c-c038-463e-8e84-5bdfc0eb96d6", false, "gnewton11@samsung.com" },
                    { "6decce51-2744-42db-94e8-7294b113f9c7", 0, "8b02545b-348a-44ac-82ad-df7474768efa", "mtennisonm@ezinearticles.com", true, false, null, null, null, "AQAAAAIAAYagAAAAELQK5qK8DRVBaWoHxMA4fuTaeJy/UxQKHI9gwsliyNpMakRxdeKHj5ILBFfSE2Es8g==", null, false, "1eb02a1a-7481-4fb2-9ebc-55a4c07ea581", false, "mtennisonm@ezinearticles.com" },
                    { "6e122525-7fa5-4325-b688-af91c12283b6", 0, "5477b3be-2f40-4a3e-b282-88655d5695e3", "fhellyer19@quantcast.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEHT8rXsM6RtOFIWpZPNJLuaHChZW26lbeNv3BQexg2+/+iR2g0+lR3gyvORFrG33zQ==", null, false, "c7a27b55-2fa8-463d-93b1-f382bf055459", false, "fhellyer19@quantcast.com" },
                    { "708c6e2e-d98a-4ecd-a2b1-7790bac1ff62", 0, "38285b79-0e7d-41b6-80a0-04c2faf970ae", "dnovaceko@bizjournals.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEFyAuI6iTslby3jCQlg+tLbJu3JocDAy0QovDqcpMSVZ56ijBxyyApOWCCJlomOt3A==", null, false, "03b80c08-a03e-4edd-9cdd-f86e9305cac9", false, "dnovaceko@bizjournals.com" },
                    { "7f8e50b6-02dd-4a82-bdc2-87432466460c", 0, "21c74779-7376-4d9f-bbc3-4a551e5ad45a", "emcavina@google.nl", true, false, null, null, null, "AQAAAAIAAYagAAAAENfUmi1e9KzELvGqcAHnJTzSS86rz0+orgoy/4SjE/HjUhOhIaxw7qBvduU9v08OsQ==", null, false, "b8e81d95-0d14-4a2c-8811-01a299d5d4a2", false, "emcavina@google.nl" },
                    { "800f6b1c-3b08-4711-b604-6e943ac4fa70", 0, "96a571db-9d7c-4f8e-92d8-d5a56db8ef82", "npett17@kickstarter.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEPeInSfDl4tjIHhXy9zJEfN75MgQLS+vUZ8F35oYwRieMGQ7zhtBfvQfrUlHytutqw==", null, false, "2f02691c-2d7f-4dac-92ce-b109e55829fb", false, "npett17@kickstarter.com" },
                    { "820477e9-5fb2-4706-85e2-bf83dfb4a343", 0, "5c70e790-f510-41db-a5bf-13adfb6ee201", "myurinovz@lulu.com", true, false, null, null, null, "AQAAAAIAAYagAAAAENXkATck84xBouqSyo9NulcY4I8ioBSO6OLXUtwbhLOZtWMGDt4FEviklYErsdiBnA==", null, false, "8a24e7f3-00e6-45f9-9c6a-0565cdc3305e", false, "myurinovz@lulu.com" },
                    { "8a8a6fcd-d73d-4e1f-8e60-669e1bbc2e0d", 0, "f7282aff-6616-4c3b-8bfb-57691a4c6d93", "bhanning12@washington.edu", true, false, null, null, null, "AQAAAAIAAYagAAAAEIjmLQ7YvxITM1dcD98//U77zKvxxI4Zi4UL3Cxj8vDNeiwuJOlQ4hU7m7T8eqDxIA==", null, false, "acb773c2-dab6-4f10-a10b-9d1212edecd8", false, "bhanning12@washington.edu" },
                    { "8bfc7072-d0c6-432d-85ca-97074d55b4ab", 0, "bd91dd5e-65a9-41e2-8259-90b847a9f400", "bstanier1a@archive.org", true, false, null, null, null, "AQAAAAIAAYagAAAAECSWf4kwKyAnzZhuDZ3x+aqjyyaIYGRAMYaV6jWBEQZqKvOKTuevuZ++mmyqlwbC5w==", null, false, "64213243-e01a-46c2-9efe-4441ea525f40", false, "bstanier1a@archive.org" },
                    { "90a95bfb-284f-45a8-a7dd-3fcbf897adf0", 0, "63b8cdc9-57ee-423f-9701-257ebdae8f64", "tplewman1d@cpanel.net", true, false, null, null, null, "AQAAAAIAAYagAAAAEJFBTkbinXTNQA4C22SvCh1oc2SIZEuwz2ijhoNzSAID3CWfWavaNjpmfpM0dHQhpQ==", null, false, "2463f6ff-0fc2-46be-96b8-74a14feb75f7", false, "tplewman1d@cpanel.net" },
                    { "9ab0426b-6314-44fc-8fdc-1b953ab97ce9", 0, "4029c470-e1c2-49f2-a546-7ea6f862acf9", "kkollasc@ucsd.edu", true, false, null, null, null, "AQAAAAIAAYagAAAAEEWYOb8CSPJGoUbiiYr0OiDaEXbh6XFJ15pbUss3gnmsfy9Vji6h6tEdzAjPSa+KHw==", null, false, "ced46bcd-67ce-4600-9d6e-9139c99edb65", false, "kkollasc@ucsd.edu" },
                    { "9c46ab79-52e6-4c40-ada0-09653f370f3b", 0, "cfb4eaba-b081-4a32-9392-2788760d3202", "dspere6@artisteer.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEAevhDE/vNdS6uZCIPyoUC73upHq4zLm5E54KHuIOrGRHvkk5lHXdYIuQb7fhuJ1Gg==", null, false, "7bb97a10-1d75-4fe5-b4d3-5728c44bc486", false, "dspere6@artisteer.com" },
                    { "9eedbdcb-8be5-409a-97e5-877123342df9", 0, "39db92e6-9fb9-4c66-af4e-9e0508fd1ecf", "lloney8@istockphoto.com", true, false, null, null, null, "AQAAAAIAAYagAAAAECtARoyxe5UK7d41I3S4ZXJPNZMJf1ueQ7zmihaTittmxg0Ev+f9ZVMjqrg0NVAxrw==", null, false, "68ea035b-c21d-41b4-8484-03f898133119", false, "lloney8@istockphoto.com" },
                    { "a2f81a56-16d2-45cf-a804-8b2c7190ebcc", 0, "44fb2374-e83b-4130-85b7-e259f9cd2c98", "ccalderheadj@wikia.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEC1SAqrtn7sO6A+kVq6pPDR2Yktj8xngVJrKPlG2ok4cjRkj4ZKeu2UACeREbOn1Mw==", null, false, "233b6988-badc-4be5-b64d-e0c029e8b696", false, "ccalderheadj@wikia.com" },
                    { "a3a770a5-cfe8-47b2-9842-0620438be419", 0, "0c5c8dcd-6bd8-4479-9608-7b1fe2677c4a", "kgarretd@gnu.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEKsk3NUgQ81tvR0tpsamoBzL0pY6u7fMYVaEJTUQnHMbhEtkuTr67D1NRkPJH9OYsQ==", null, false, "08b52f4f-5f54-4106-8de2-02c7a3097355", false, "kgarretd@gnu.org" },
                    { "a4ef47c3-6294-4fd1-a655-f176f857413d", 0, "50962be1-d826-4878-b40e-22cffb508b71", "bmabbottn@sfgate.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEL50KcKEbkoFz8H5V33a5rnzOpGnE/65pbL+LOyvIn3z0GABJuXsnh4ca7/M0TGr9g==", null, false, "4b2068ea-241d-4d27-8563-aff08034762b", false, "bmabbottn@sfgate.com" },
                    { "a56db660-2f77-4362-95ed-87db84c1d324", 0, "c2730e98-5e4e-4c35-85b8-7f0a6711af56", "jpashler13@mozilla.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEL3qbLGcGCv/AdNMFQYdPKHi6MEzyMdyavDSB4B6nU6S79ft1tr+wcbuydjE0JKeHQ==", null, false, "51685149-b0b6-421a-a7d3-8845db19f3d9", false, "jpashler13@mozilla.org" },
                    { "a8fd9551-d644-42ae-a2b9-a158c410295f", 0, "5bf12df9-021a-44c7-8014-1f816ab5c25f", "tcamilletti18@addtoany.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEPUzfKcWmulyy+DghVUFL1QCToz7umSUdaiU+/6UfonwLOWmxmcQUbbtmhXpaE2QVg==", null, false, "5d79a2ed-1d60-470c-b472-cca54442b1b5", false, "tcamilletti18@addtoany.com" },
                    { "b539e698-e163-4256-9d8a-8b0914f4b562", 0, "157f6fce-59e1-4784-ad47-d8129386a97a", "fguilliattx@businessweek.com", true, false, null, null, null, "AQAAAAIAAYagAAAAENj/1EbhLOLK0zDrZoXYYlQZPJgJxBjsmYOSaON5egc1y4ZPKWJrK6F6ldbhyM3d1g==", null, false, "361d7428-0def-4ed1-9082-d58cec7d81c8", false, "fguilliattx@businessweek.com" },
                    { "bba3514d-0def-46d0-b040-a0ea166de427", 0, "a62fb2fd-1add-4556-a73b-5f54f0f92483", "dtomaellow@statcounter.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEPW+4CNCT/7phk8fKTuP4QCQruVGmhICmf25i5scA9MQXpKkPpRgjkOyXJ1sFy066g==", null, false, "34ed173b-6c17-4b3c-98e6-9c3d357bb2ff", false, "dtomaellow@statcounter.com" },
                    { "c3b94c40-d5c3-45d9-b6fb-6035a05b1daf", 0, "31d40ba1-c1ad-4519-ab31-1b5ca15430ee", "hwitt3@creativecommons.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEFTJh9t3YufKw5jxMypbqJenq9WXzfV6YEt0NvbAKHsA4WuzP/5LJi8rVVsejoqfVw==", null, false, "cedd6cb5-375f-4fdf-8d1a-2c828fc4d0d8", false, "hwitt3@creativecommons.org" },
                    { "c5df019c-86fc-421c-a21a-7b6b616c1170", 0, "5830ec98-3c35-4617-97dd-3eeaeff1c9e0", "jarstingallf@mediafire.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEEa5hhX20PatJxgws4Wt7tGE6rIoU/A/sOge24TzBWChD3Sy2hY9NQxKlg93pmOoHw==", null, false, "ae9b62aa-1f71-427c-b02f-ad3500166999", false, "jarstingallf@mediafire.com" },
                    { "cf5b10cf-683a-4050-8ef3-7dd90dee43cc", 0, "dae762f1-6dbc-40f9-a6b1-df85f81883c0", "asedwortht@phoca.cz", true, false, null, null, null, "AQAAAAIAAYagAAAAEPh63qPYHqO171A5O50d1tQmtAgtmj4YKdRCveStiF1bJp2DvH0d5k+AZUw8TpZkFw==", null, false, "c96aee48-cd59-4ed2-8e0f-9283911ebb36", false, "asedwortht@phoca.cz" },
                    { "d31378ea-d07e-4fe6-b16d-57b9f8d7ea5c", 0, "f9ae821b-e43d-4617-b445-b2bbd74f20c0", "sartoisi@about.me", true, false, null, null, null, "AQAAAAIAAYagAAAAENGX5jNjWKPbH7AoyNneLTSYh5ZfqQ8UCDZ6jlwmN92EzDwLBO864sIRt8nrL8guqg==", null, false, "5050a387-6a21-4864-9331-51f109b25e03", false, "sartoisi@about.me" },
                    { "e6c52d57-24b6-4524-be10-eb7bce4d3217", 0, "d179bbb2-ca7f-48c4-a69f-282e37e2f97e", "admin@localhost.com", true, false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEL2yQMoIciSfWVGL3/Rx7CRS/11H8iWEnoMgyKR23fnaUobMl8PFwlzIYGMZ5+XIOg==", null, false, "e4752691-7914-460f-8b5f-0650ae4bc319", false, "admin@localhost.com" },
                    { "e8d25102-d07d-4f11-9f86-b2b79d69db7c", 0, "99bedccb-da0e-479b-9330-a5ceac7b9d7e", "ksheekeyh@dot.gov", true, false, null, null, null, "AQAAAAIAAYagAAAAEAEB1OirkIvev0B9RAmNC5hfKrmI/Ah/ERkMek9/bhmf07UkhxnT9TYehBMvGmwvmg==", null, false, "dbf0b3cb-91f7-4beb-a59a-9fafb964988e", false, "ksheekeyh@dot.gov" },
                    { "ebc07865-a3c0-41c5-aee6-d6159538212c", 0, "d896443a-a4ba-4133-98d4-6f936bee5e68", "mcreek15@cpanel.net", true, false, null, null, null, "AQAAAAIAAYagAAAAEA/6qq0EN2isQbH0/CRJzUS5R30HDWEi+sGBUgKo/KhV5XwOJO0g0WWyv+MZVqQGkQ==", null, false, "fec0f691-e2e1-40a5-acdd-ff4c7d3ce545", false, "mcreek15@cpanel.net" },
                    { "f0add835-acd5-4e6b-b50b-7956945a44ca", 0, "5eceb2f9-a80f-441a-9fef-73075a9f859d", "kdablinq@wikia.com", true, false, null, null, null, "AQAAAAIAAYagAAAAEOHbiPQ2ybnareJ0JEJzGzrvirMPf7ufvsrTDqU/PoV3unrwwZoPzRyPB13t/WXQlg==", null, false, "2195fe14-2ebc-4676-a034-545f7fa3006e", false, "kdablinq@wikia.com" },
                    { "f3ed2dcd-fbb3-4545-85ca-4709c0624818", 0, "de63fc58-8d15-4302-8c8b-d7faedc0e4cc", "jmyrick0@edublogs.org", true, false, null, null, null, "AQAAAAIAAYagAAAAEPeH4GCUlVq0cYOp3ARhuIE2Xwy944doYoU5MSFgSToXSK/QP/WFud5RP1PKI9bfRQ==", null, false, "d71a1c1f-dfaf-49f2-839d-9c5f60c91985", false, "jmyrick0@edublogs.org" },
                    { "f7355c55-1d35-4a22-8b9d-f1eae76a6d64", 0, "79b07880-9b91-4a2e-a10c-8ad7626585f8", "emolinesv@stanford.edu", true, false, null, null, null, "AQAAAAIAAYagAAAAEBsKReQnC7jz6IicALNQSF1tEToIL0MCHVyX93Ny4KIXKMPuwKTeHeKqk1v6HeLIjg==", null, false, "a8f2772d-1e32-4c6c-9604-fffbdd3db69a", false, "emolinesv@stanford.edu" },
                    { "fc3d628c-963e-4038-9ce4-60df84e978a4", 0, "62ec528b-d91f-4984-96c3-2e286ceb7fae", "pmanuelli9@samsung.com", true, false, null, null, null, "AQAAAAIAAYagAAAAECNm3miSo1JY2rRwBo4V0KR/ImkiOTA9rGw3t5DRyEJKrE3y9BVU20GwodiGsRvz9A==", null, false, "dbd3b3a3-eb3a-41b2-b2bc-2b69efb0e39b", false, "pmanuelli9@samsung.com" }
>>>>>>>> fe6ffce7dfb097d284fa20ca0154f4d277289212:Persistence/Migrations/20230622115701_InitialCreate.cs
                });

            migrationBuilder.InsertData(
                table: "Divisions",
                columns: new[] { "Id", "DateCreated", "LastModifiedDate", "Level" },
                values: new object[,]
                {
                    { 1L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 3L, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 }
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
                table: "Notifications",
                columns: new[] { "Id", "Content", "DateCreated", "IsRead", "LastModifiedDate", "Title", "Type", "UserId" },
                values: new object[,]
                {
                    { 1L, "Notification Content 1", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Notification Title 1", 0, "f3ed2dcd-fbb3-4545-85ca-4709c0624818" },
                    { 2L, "Notification Content 2", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Notification Title 2", 0, "f3ed2dcd-fbb3-4545-85ca-4709c0624818" },
                    { 3L, "Notification Content 3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Notification Title 3", 0, "f3ed2dcd-fbb3-4545-85ca-4709c0624818" }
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
                name: "IX_Submissions_AppUserId",
                table: "Submissions",
                column: "AppUserId");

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
                name: "Blogs");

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

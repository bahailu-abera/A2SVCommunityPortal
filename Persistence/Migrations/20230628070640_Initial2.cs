using Microsoft.EntityFrameworkCore.Migrations;

using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Applications",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        Status = table.Column<int>(type: "integer", nullable: false),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applications", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table =>
                    new
                    {
                        Id = table.Column<string>(type: "text", nullable: false),
                        Name = table.Column<string>(
                            type: "character varying(256)",
                            maxLength: 256,
                            nullable: true
                        ),
                        NormalizedName = table.Column<string>(
                            type: "character varying(256)",
                            maxLength: 256,
                            nullable: true
                        ),
                        ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table =>
                    new
                    {
                        Id = table.Column<string>(type: "text", nullable: false),
                        UserName = table.Column<string>(
                            type: "character varying(256)",
                            maxLength: 256,
                            nullable: true
                        ),
                        NormalizedUserName = table.Column<string>(
                            type: "character varying(256)",
                            maxLength: 256,
                            nullable: true
                        ),
                        Email = table.Column<string>(
                            type: "character varying(256)",
                            maxLength: 256,
                            nullable: true
                        ),
                        NormalizedEmail = table.Column<string>(
                            type: "character varying(256)",
                            maxLength: 256,
                            nullable: true
                        ),
                        EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                        PasswordHash = table.Column<string>(type: "text", nullable: true),
                        SecurityStamp = table.Column<string>(type: "text", nullable: true),
                        ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                        PhoneNumber = table.Column<string>(type: "text", nullable: true),
                        PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                        TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                        LockoutEnd = table.Column<DateTimeOffset>(
                            type: "timestamp with time zone",
                            nullable: true
                        ),
                        LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                        AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Announcements",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        Title = table.Column<string>(type: "text", nullable: true),
                        Description = table.Column<string>(type: "text", nullable: true),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Announcements", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Contests",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        Title = table.Column<string>(type: "text", nullable: true),
                        Description = table.Column<string>(type: "text", nullable: true),
                        Date = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        Link = table.Column<string>(type: "text", nullable: true),
                        GymId = table.Column<long>(type: "bigint", nullable: false),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contests", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Divisions",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        Level = table.Column<int>(type: "integer", nullable: false),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Divisions", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Files",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        Url = table.Column<string>(type: "text", nullable: true),
                        Type = table.Column<string>(type: "text", nullable: true),
                        PublicId = table.Column<string>(type: "text", nullable: true),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Files", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "ResourceTopics",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        Title = table.Column<string>(type: "text", nullable: true),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResourceTopics", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Steps",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        StepName = table.Column<string>(type: "text", nullable: true),
                        Description = table.Column<string>(type: "text", nullable: true),
                        Order = table.Column<int>(type: "integer", nullable: false),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Steps", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<int>(type: "integer", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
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
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<int>(type: "integer", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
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
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table =>
                    new
                    {
                        LoginProvider = table.Column<string>(type: "text", nullable: false),
                        ProviderKey = table.Column<string>(type: "text", nullable: false),
                        ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                        UserId = table.Column<string>(type: "text", nullable: false)
                    },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_AspNetUserLogins",
                        x => new { x.LoginProvider, x.ProviderKey }
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table =>
                    new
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
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table =>
                    new
                    {
                        UserId = table.Column<string>(type: "text", nullable: false),
                        LoginProvider = table.Column<string>(type: "text", nullable: false),
                        Name = table.Column<string>(type: "text", nullable: false),
                        Value = table.Column<string>(type: "text", nullable: true)
                    },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_AspNetUserTokens",
                        x =>
                            new
                            {
                                x.UserId,
                                x.LoginProvider,
                                x.Name
                            }
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        Title = table.Column<string>(type: "text", nullable: true),
                        Content = table.Column<string>(type: "text", nullable: true),
                        Type = table.Column<int>(type: "integer", nullable: false),
                        IsRead = table.Column<bool>(type: "boolean", nullable: false),
                        UserId = table.Column<string>(type: "text", nullable: true),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Waitlists",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        Status = table.Column<int>(type: "integer", nullable: false),
                        AppUserId = table.Column<string>(type: "text", nullable: true),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Waitlists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Waitlists_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        Name = table.Column<string>(type: "text", nullable: true),
                        ContestId = table.Column<long>(type: "bigint", nullable: false),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Contests_ContestId",
                        column: x => x.ContestId,
                        principalTable: "Contests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Standings",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        Rank = table.Column<int>(type: "integer", nullable: false),
                        QuestionsSolved = table.Column<int>(type: "integer", nullable: false),
                        ContestId = table.Column<long>(type: "bigint", nullable: false),
                        UserId = table.Column<string>(type: "text", nullable: true),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Standings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Standings_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Standings_Contests_ContestId",
                        column: x => x.ContestId,
                        principalTable: "Contests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        Name = table.Column<string>(type: "text", nullable: true),
                        Capacity = table.Column<int>(type: "integer", nullable: false),
                        MembersCount = table.Column<int>(type: "integer", nullable: false),
                        TelegramLink = table.Column<string>(type: "text", nullable: true),
                        DivisionId = table.Column<long>(type: "bigint", nullable: false),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Groups_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Resources",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        Title = table.Column<string>(type: "text", nullable: true),
                        Content = table.Column<string>(type: "text", nullable: true),
                        TopicId = table.Column<long>(type: "bigint", nullable: false),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Resources_ResourceTopics_TopicId",
                        column: x => x.TopicId,
                        principalTable: "ResourceTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "SubSteps",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        MainStepId = table.Column<long>(type: "bigint", nullable: false),
                        SubStepName = table.Column<string>(type: "text", nullable: true),
                        Description = table.Column<string>(type: "text", nullable: true),
                        Order = table.Column<int>(type: "integer", nullable: false),
                        ConstraintSpecification = table.Column<string>(
                            type: "text",
                            nullable: true
                        ),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubSteps_Steps_MainStepId",
                        column: x => x.MainStepId,
                        principalTable: "Steps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Submissions",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
                        UserId = table.Column<string>(type: "text", nullable: true),
                        QuestionId = table.Column<long>(type: "bigint", nullable: false),
                        Link = table.Column<string>(type: "text", nullable: true),
                        ContestId = table.Column<long>(type: "bigint", nullable: false),
                        When = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        Verdict = table.Column<string>(type: "text", nullable: true),
                        DateCreated = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        ),
                        LastModifiedDate = table.Column<DateTime>(
                            type: "timestamp without time zone",
                            nullable: false
                        )
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Submissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Submissions_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Submissions_Contests_ContestId",
                        column: x => x.ContestId,
                        principalTable: "Contests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_Submissions_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table =>
                    new
                    {
                        Id = table
                            .Column<long>(type: "bigint", nullable: false)
                            .Annotation(
                                "Npgsql:ValueGenerationStrategy",
                                NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                            ),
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
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_UserProfiles_Files_AvatarUploadedFileId",
                        column: x => x.AvatarUploadedFileId,
                        principalTable: "Files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_UserProfiles_Files_CvUploadedFileId",
                        column: x => x.CvUploadedFileId,
                        principalTable: "Files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_UserProfiles_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull
                    );
                }
            );

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "6123c2b5bf21e81f7ccf9385", null, "Student", "STUDENT" },
                    { "6123c2c9bf21e81f7ccf9386", null, "HeadOfEducation", "HEAD_OF_EDUCATION" }
                }
            );

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[]
                {
                    "Id",
                    "AccessFailedCount",
                    "ConcurrencyStamp",
                    "Email",
                    "EmailConfirmed",
                    "LockoutEnabled",
                    "LockoutEnd",
                    "NormalizedEmail",
                    "NormalizedUserName",
                    "PasswordHash",
                    "PhoneNumber",
                    "PhoneNumberConfirmed",
                    "SecurityStamp",
                    "TwoFactorEnabled",
                    "UserName"
                },
                values: new object[]
                {
                    "e6c52d57-24b6-4524-be10-eb7bce4d3217",
                    0,
                    "88c163e9-97f0-4eb3-a687-774fac386ab9",
                    "admin@localhost.com",
                    true,
                    false,
                    null,
                    "ADMIN@LOCALHOST.COM",
                    "ADMIN@LOCALHOST.COM",
                    "AQAAAAIAAYagAAAAEGft5yAG8fC8T+U4azwLF6KeLxui8fwgIrYSZTn0lBlo3vzKG0/GHFzMwz8JqP8Mog==",
                    null,
                    false,
                    "2a0117ba-7a91-4d49-ae91-2f79353405e8",
                    false,
                    "admin@localhost.com"
                }
            );

            migrationBuilder.InsertData(
                table: "Contests",
                columns: new[]
                {
                    "Id",
                    "Date",
                    "DateCreated",
                    "Description",
                    "GymId",
                    "LastModifiedDate",
                    "Link",
                    "Title"
                },
                values: new object[,]
                {
                    {
                        1L,
                        new DateTime(2021, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "A2SV (Remote) Contest 25 Description",
                        447850L,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "https://codeforces.com/gym/447850",
                        "A2SV (Remote) Contest 25"
                    },
                    {
                        2L,
                        new DateTime(2021, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "A2SV (Remote) Contest 27 Description",
                        450159L,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "https://codeforces.com/gym/450159",
                        "A2SV (Remote) Contest 27"
                    }
                }
            );

            migrationBuilder.InsertData(
                table: "Divisions",
                columns: new[] { "Id", "DateCreated", "LastModifiedDate", "Level" },
                values: new object[,]
                {
                    {
                        1L,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        1
                    },
                    {
                        2L,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        2
                    },
                    {
                        3L,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        3
                    }
                }
            );

            migrationBuilder.InsertData(
                table: "ResourceTopics",
                columns: new[] { "Id", "DateCreated", "LastModifiedDate", "Title" },
                values: new object[,]
                {
                    {
                        1L,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "C#"
                    },
                    {
                        2L,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "JavaScript"
                    }
                }
            );

            migrationBuilder.InsertData(
                table: "Steps",
                columns: new[]
                {
                    "Id",
                    "DateCreated",
                    "Description",
                    "LastModifiedDate",
                    "Order",
                    "StepName"
                },
                values: new object[,]
                {
                    {
                        1L,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Register to the system",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        1,
                        "Register"
                    },
                    {
                        2L,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Complete the prerequisites",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        2,
                        "Prerequisites"
                    },
                    {
                        3L,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Apply to the program",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        3,
                        "Application"
                    },
                    {
                        4L,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Wait for the results",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        4,
                        "Waitlist"
                    }
                }
            );

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[]
                {
                    "6123c2c9bf21e81f7ccf9386",
                    "e6c52d57-24b6-4524-be10-eb7bce4d3217"
                }
            );

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[]
                {
                    "Id",
                    "Content",
                    "DateCreated",
                    "IsRead",
                    "LastModifiedDate",
                    "Title",
                    "Type",
                    "UserId"
                },
                values: new object[,]
                {
                    {
                        1L,
                        "Notification Content 1",
                        new DateTime(2021, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        false,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Notification Title 1",
                        0,
                        "e6c52d57-24b6-4524-be10-eb7bce4d3217"
                    },
                    {
                        2L,
                        "Notification Content 2",
                        new DateTime(2021, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        false,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Notification Title 2",
                        0,
                        "e6c52d57-24b6-4524-be10-eb7bce4d3217"
                    },
                    {
                        3L,
                        "Notification Content 3",
                        new DateTime(2021, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        false,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Notification Title 3",
                        0,
                        "e6c52d57-24b6-4524-be10-eb7bce4d3217"
                    }
                }
            );

            migrationBuilder.InsertData(
                table: "Resources",
                columns: new[]
                {
                    "Id",
                    "Content",
                    "DateCreated",
                    "LastModifiedDate",
                    "Title",
                    "TopicId"
                },
                values: new object[,]
                {
                    {
                        1L,
                        "C# is a general-purpose, multi-paradigm programming language encompassing static typing, strong typing, lexically scoped, imperative, declarative, functional, generic, object-oriented (class-based), and component-oriented programming disciplines.",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "C#",
                        1L
                    },
                    {
                        2L,
                        "C# is a general-purpose, multi-paradigm programming language encompassing static typing, strong typing, lexically scoped, imperative, declarative, functional, generic, object-oriented (class-based), and component-oriented programming disciplines.",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "C#",
                        1L
                    },
                    {
                        3L,
                        "C# is a general-purpose, multi-paradigm programming language encompassing static typing, strong typing, lexically scoped, imperative, declarative, functional, generic, object-oriented (class-based), and component-oriented programming disciplines.",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "C#",
                        1L
                    }
                }
            );

            migrationBuilder.InsertData(
                table: "SubSteps",
                columns: new[]
                {
                    "Id",
                    "ConstraintSpecification",
                    "DateCreated",
                    "Description",
                    "LastModifiedDate",
                    "MainStepId",
                    "Order",
                    "SubStepName"
                },
                values: new object[,]
                {
                    {
                        1L,
                        "true",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Register to the system",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        1L,
                        1,
                        "Register"
                    },
                    {
                        2L,
                        "true",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Solve 3 problems on our platform. You can solve any problem you want.",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        2L,
                        1,
                        "Solve 3 problems"
                    },
                    {
                        3L,
                        "NumberOfContestsParticipatedIn >= 2",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Participate in two of our upcoming contests. Contests usually run on Saturday afternoons GMT+3.",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        2L,
                        2,
                        "Participate in the 2 contests"
                    },
                    {
                        4L,
                        "IsProfileComplete",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Complete your profile with your personal information.",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        3L,
                        1,
                        "Complete your profile"
                    },
                    {
                        5L,
                        "IsInWaitList",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Apply to the program by clicking the apply button.",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        3L,
                        2,
                        "Apply to the program"
                    },
                    {
                        6L,
                        "IsAcceptedInWaitList",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Wait for the results to be announced.",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        4L,
                        1,
                        "Wait for the results"
                    }
                }
            );

            migrationBuilder.InsertData(
                table: "UserProfiles",
                columns: new[]
                {
                    "Id",
                    "AppUserId",
                    "AvatarUploadedFileId",
                    "CodeforcesHandle",
                    "Country",
                    "CvUploadedFileId",
                    "Department",
                    "FavoriteLanguage",
                    "FullName",
                    "GitHubHandle",
                    "GraduationYear",
                    "GroupId",
                    "HackerrankHandle",
                    "LeetCodeHandle",
                    "LinkedInHandle",
                    "PhoneNumber",
                    "ShortBio",
                    "TelegramUsername",
                    "University"
                },
                values: new object[]
                {
                    1L,
                    "e6c52d57-24b6-4524-be10-eb7bce4d3217",
                    null,
                    "a2sv",
                    null,
                    null,
                    null,
                    null,
                    "Admin",
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    "+251937363056",
                    null,
                    "a2sv_community_official",
                    null
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail"
            );

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_Groups_DivisionId",
                table: "Groups",
                column: "DivisionId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Questions_ContestId",
                table: "Questions",
                column: "ContestId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Resources_TopicId",
                table: "Resources",
                column: "TopicId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Standings_ContestId",
                table: "Standings",
                column: "ContestId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Standings_UserId",
                table: "Standings",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Steps_Id_Order",
                table: "Steps",
                columns: new[] { "Id", "Order" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_Steps_Order",
                table: "Steps",
                column: "Order",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_Submissions_ContestId",
                table: "Submissions",
                column: "ContestId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Submissions_QuestionId",
                table: "Submissions",
                column: "QuestionId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Submissions_UserId",
                table: "Submissions",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SubSteps_MainStepId",
                table: "SubSteps",
                column: "MainStepId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_AppUserId",
                table: "UserProfiles",
                column: "AppUserId",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_AvatarUploadedFileId",
                table: "UserProfiles",
                column: "AvatarUploadedFileId",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_CvUploadedFileId",
                table: "UserProfiles",
                column: "CvUploadedFileId",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_GroupId",
                table: "UserProfiles",
                column: "GroupId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Waitlists_AppUserId",
                table: "Waitlists",
                column: "AppUserId",
                unique: true
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Applications");

            migrationBuilder.DropTable(name: "AspNetRoleClaims");

            migrationBuilder.DropTable(name: "AspNetUserClaims");

            migrationBuilder.DropTable(name: "AspNetUserLogins");

            migrationBuilder.DropTable(name: "AspNetUserRoles");

            migrationBuilder.DropTable(name: "AspNetUserTokens");

            migrationBuilder.DropTable(name: "Announcements");

            migrationBuilder.DropTable(name: "Notifications");

            migrationBuilder.DropTable(name: "Resources");

            migrationBuilder.DropTable(name: "Standings");

            migrationBuilder.DropTable(name: "Submissions");

            migrationBuilder.DropTable(name: "SubSteps");

            migrationBuilder.DropTable(name: "UserProfiles");

            migrationBuilder.DropTable(name: "Waitlists");

            migrationBuilder.DropTable(name: "AspNetRoles");

            migrationBuilder.DropTable(name: "ResourceTopics");

            migrationBuilder.DropTable(name: "Questions");

            migrationBuilder.DropTable(name: "Steps");

            migrationBuilder.DropTable(name: "Files");

            migrationBuilder.DropTable(name: "Groups");

            migrationBuilder.DropTable(name: "AspNetUsers");

            migrationBuilder.DropTable(name: "Contests");

            migrationBuilder.DropTable(name: "Divisions");
        }
    }
}

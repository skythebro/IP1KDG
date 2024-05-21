using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phygital.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblParticipantEmails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    SubThemeId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblParticipantEmails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblParticipantEmails_tblSubThemes_SubThemeId",
                        column: x => x.SubThemeId,
                        principalTable: "tblSubThemes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblParticipation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TimeStarted = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TimeStopped = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ParticipationQuestionAnswersId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblParticipation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblSubPlatforms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSubPlatforms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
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
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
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
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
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
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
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
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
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
                name: "PlatformManager",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlatformManager", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlatformManager_AspNetUsers_Id",
                        column: x => x.Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Manager",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    SubPlatformId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manager", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Manager_AspNetUsers_Id",
                        column: x => x.Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Manager_tblSubPlatforms_SubPlatformId",
                        column: x => x.SubPlatformId,
                        principalTable: "tblSubPlatforms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlatformStyleDb",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SubPlatformId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlatformStyleDb", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlatformStyleDb_tblSubPlatforms_SubPlatformId",
                        column: x => x.SubPlatformId,
                        principalTable: "tblSubPlatforms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblThemes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    State = table.Column<bool>(type: "INTEGER", nullable: false),
                    SubPlatformId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblThemes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblThemes_tblSubPlatforms_SubPlatformId",
                        column: x => x.SubPlatformId,
                        principalTable: "tblSubPlatforms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    SubPlatformId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_AspNetUsers_Id",
                        column: x => x.Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_User_tblSubPlatforms_SubPlatformId",
                        column: x => x.SubPlatformId,
                        principalTable: "tblSubPlatforms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblPlatforms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    PlatformStyleId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPlatforms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblPlatforms_PlatformStyleDb_PlatformStyleId",
                        column: x => x.PlatformStyleId,
                        principalTable: "PlatformStyleDb",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblSubThemes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Content = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ThemeId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSubThemes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblSubThemes_tblThemes_ThemeId",
                        column: x => x.ThemeId,
                        principalTable: "tblThemes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Guide",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    SubThemeId = table.Column<int>(type: "INTEGER", nullable: true),
                    SubPlatformId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guide", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Guide_AspNetUsers_Id",
                        column: x => x.Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Guide_tblSubPlatforms_SubPlatformId",
                        column: x => x.SubPlatformId,
                        principalTable: "tblSubPlatforms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Guide_tblSubThemes_SubThemeId",
                        column: x => x.SubThemeId,
                        principalTable: "tblSubThemes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tblFlows",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Paused = table.Column<bool>(type: "INTEGER", nullable: false),
                    SubThemeId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFlows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblFlows_tblSubThemes_SubThemeId",
                        column: x => x.SubThemeId,
                        principalTable: "tblSubThemes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblReactionPost",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Content = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsIdea = table.Column<bool>(type: "INTEGER", nullable: false),
                    SubThemeId = table.Column<int>(type: "INTEGER", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblReactionPost", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblReactionPost_tblSubThemes_SubThemeId",
                        column: x => x.SubThemeId,
                        principalTable: "tblSubThemes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FlowParticipation",
                columns: table => new
                {
                    FlowId = table.Column<int>(type: "INTEGER", nullable: false),
                    ParticipantsId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlowParticipation", x => new { x.FlowId, x.ParticipantsId });
                    table.ForeignKey(
                        name: "FK_FlowParticipation_tblFlows_FlowId",
                        column: x => x.FlowId,
                        principalTable: "tblFlows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FlowParticipation_tblParticipation_ParticipantsId",
                        column: x => x.ParticipantsId,
                        principalTable: "tblParticipation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCircularFlows",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCircularFlows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCircularFlows_tblFlows_Id",
                        column: x => x.Id,
                        principalTable: "tblFlows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblFlowNodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Active = table.Column<bool>(type: "INTEGER", nullable: false),
                    Order = table.Column<int>(type: "INTEGER", nullable: false),
                    FirstNode = table.Column<bool>(type: "INTEGER", nullable: false),
                    FlowId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFlowNodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblFlowNodes_tblFlows_FlowId",
                        column: x => x.FlowId,
                        principalTable: "tblFlows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblLinearFlows",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblLinearFlows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblLinearFlows_tblFlows_Id",
                        column: x => x.Id,
                        principalTable: "tblFlows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblInformation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    NextNodeId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblInformation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblInformation_tblFlowNodes_Id",
                        column: x => x.Id,
                        principalTable: "tblFlowNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblInformation_tblFlowNodes_NextNodeId",
                        column: x => x.NextNodeId,
                        principalTable: "tblFlowNodes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tblNotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Time = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FlowNodeId = table.Column<int>(type: "INTEGER", nullable: false),
                    GuideId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblNotes_Guide_GuideId",
                        column: x => x.GuideId,
                        principalTable: "Guide",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblNotes_tblFlowNodes_FlowNodeId",
                        column: x => x.FlowNodeId,
                        principalTable: "tblFlowNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblQuestions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    QuestionName = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblQuestions_tblFlowNodes_Id",
                        column: x => x.Id,
                        principalTable: "tblFlowNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblAnswerOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    QuestionId = table.Column<int>(type: "INTEGER", nullable: false),
                    NextNodeId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblAnswerOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblAnswerOptions_tblFlowNodes_NextNodeId",
                        column: x => x.NextNodeId,
                        principalTable: "tblFlowNodes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblAnswerOptions_tblQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "tblQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblParticipationQuestionAnswer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuestionId = table.Column<int>(type: "INTEGER", nullable: false),
                    ParticipationId = table.Column<int>(type: "INTEGER", nullable: false),
                    OpenQuestionAnswer = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblParticipationQuestionAnswer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblParticipationQuestionAnswer_tblParticipation_ParticipationId",
                        column: x => x.ParticipationId,
                        principalTable: "tblParticipation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblParticipationQuestionAnswer_tblQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "tblQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblParticipationQuestionAnswerOption",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ParticipationQuestionAnswerId = table.Column<int>(type: "INTEGER", nullable: false),
                    AnswerOptionId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblParticipationQuestionAnswerOption", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblParticipationQuestionAnswerOption_tblAnswerOptions_AnswerOptionId",
                        column: x => x.AnswerOptionId,
                        principalTable: "tblAnswerOptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblParticipationQuestionAnswerOption_tblParticipationQuestionAnswer_ParticipationQuestionAnswerId",
                        column: x => x.ParticipationQuestionAnswerId,
                        principalTable: "tblParticipationQuestionAnswer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                name: "IX_AspNetUsers_Email",
                table: "AspNetUsers",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FlowParticipation_ParticipantsId",
                table: "FlowParticipation",
                column: "ParticipantsId");

            migrationBuilder.CreateIndex(
                name: "IX_Guide_Id",
                table: "Guide",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Guide_SubPlatformId",
                table: "Guide",
                column: "SubPlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Guide_SubThemeId",
                table: "Guide",
                column: "SubThemeId");

            migrationBuilder.CreateIndex(
                name: "IX_Manager_Id",
                table: "Manager",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Manager_SubPlatformId",
                table: "Manager",
                column: "SubPlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_PlatformManager_Id",
                table: "PlatformManager",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlatformStyleDb_SubPlatformId",
                table: "PlatformStyleDb",
                column: "SubPlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_tblAnswerOptions_NextNodeId",
                table: "tblAnswerOptions",
                column: "NextNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblAnswerOptions_QuestionId",
                table: "tblAnswerOptions",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_tblFlowNodes_FlowId",
                table: "tblFlowNodes",
                column: "FlowId");

            migrationBuilder.CreateIndex(
                name: "IX_tblFlows_SubThemeId",
                table: "tblFlows",
                column: "SubThemeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblInformation_NextNodeId",
                table: "tblInformation",
                column: "NextNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblNotes_FlowNodeId",
                table: "tblNotes",
                column: "FlowNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblNotes_GuideId",
                table: "tblNotes",
                column: "GuideId");

            migrationBuilder.CreateIndex(
                name: "IX_tblParticipationQuestionAnswer_ParticipationId",
                table: "tblParticipationQuestionAnswer",
                column: "ParticipationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblParticipationQuestionAnswer_QuestionId",
                table: "tblParticipationQuestionAnswer",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_tblParticipationQuestionAnswerOption_AnswerOptionId",
                table: "tblParticipationQuestionAnswerOption",
                column: "AnswerOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_tblParticipationQuestionAnswerOption_ParticipationQuestionAnswerId",
                table: "tblParticipationQuestionAnswerOption",
                column: "ParticipationQuestionAnswerId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPlatforms_PlatformStyleId",
                table: "tblPlatforms",
                column: "PlatformStyleId");

            migrationBuilder.CreateIndex(
                name: "IX_tblParticipantEmails_SubThemeId",
                table: "tblParticipantEmails",
                column: "SubThemeId");
            
            migrationBuilder.CreateIndex(
                name: "IX_tblReactionPost_SubThemeId",
                table: "tblReactionPost",
                column: "SubThemeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblSubThemes_ThemeId",
                table: "tblSubThemes",
                column: "ThemeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblThemes_SubPlatformId",
                table: "tblThemes",
                column: "SubPlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_User_Id",
                table: "User",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_SubPlatformId",
                table: "User",
                column: "SubPlatformId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "FlowParticipation");

            migrationBuilder.DropTable(
                name: "Manager");

            migrationBuilder.DropTable(
                name: "PlatformManager");

            migrationBuilder.DropTable(
                name: "tblCircularFlows");

            migrationBuilder.DropTable(
                name: "tblInformation");

            migrationBuilder.DropTable(
                name: "tblLinearFlows");

            migrationBuilder.DropTable(
                name: "tblNotes");

            migrationBuilder.DropTable(
                name: "tblParticipantEmails");

            migrationBuilder.DropTable(
                name: "tblParticipationQuestionAnswerOption");

            migrationBuilder.DropTable(
                name: "tblPlatforms");

            migrationBuilder.DropTable(
                name: "tblReactionPost");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Guide");

            migrationBuilder.DropTable(
                name: "tblAnswerOptions");

            migrationBuilder.DropTable(
                name: "tblParticipationQuestionAnswer");

            migrationBuilder.DropTable(
                name: "PlatformStyleDb");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "tblParticipation");

            migrationBuilder.DropTable(
                name: "tblQuestions");

            migrationBuilder.DropTable(
                name: "tblFlowNodes");

            migrationBuilder.DropTable(
                name: "tblFlows");

            migrationBuilder.DropTable(
                name: "tblSubThemes");

            migrationBuilder.DropTable(
                name: "tblThemes");

            migrationBuilder.DropTable(
                name: "tblSubPlatforms");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EducationalManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Configurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Consumables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    MinimumStockLevel = table.Column<int>(type: "int", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consumables", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExaminationBoards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ContactEmail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContactPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExaminationBoards", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GroupName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfilePicture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsEmailVerified = table.Column<bool>(type: "bit", nullable: false),
                    IsPhoneVerified = table.Column<bool>(type: "bit", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OtpCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtpExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OtpType = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Trades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsEmailVerified = table.Column<bool>(type: "bit", nullable: false),
                    IsPhoneVerified = table.Column<bool>(type: "bit", nullable: false),
                    ProfilePicture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OtpCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtpExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OtpType = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentUserId = table.Column<int>(type: "int", nullable: false),
                    GRNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CNIC = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    NicIssueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PlaceOfBirth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Qualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastSchoolAttended = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FatherName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FatherCNIC = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    FatherPhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    FatherProfession = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FatherWorkAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnrollmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsFeePaid = table.Column<bool>(type: "bit", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentProfiles_StudentUsers_StudentUserId",
                        column: x => x.StudentUserId,
                        principalTable: "StudentUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExaminationBoardTrades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExaminationBoardId = table.Column<int>(type: "int", nullable: false),
                    TradeId = table.Column<int>(type: "int", nullable: false),
                    DurationInMonths = table.Column<int>(type: "int", nullable: false),
                    Fee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsFree = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExaminationBoardTrades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExaminationBoardTrades_ExaminationBoards_ExaminationBoardId",
                        column: x => x.ExaminationBoardId,
                        principalTable: "ExaminationBoards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExaminationBoardTrades_Trades_TradeId",
                        column: x => x.TradeId,
                        principalTable: "Trades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    StudentUserId = table.Column<int>(type: "int", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Entity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OldValues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogs_StudentUsers_StudentUserId",
                        column: x => x.StudentUserId,
                        principalTable: "StudentUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Faculties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CNIC = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Qualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Experience = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaritalStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReferenceEmployeeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JoiningDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faculties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Faculties_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentProfileId = table.Column<int>(type: "int", nullable: false),
                    FeeType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionReference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeTransactions_StudentProfiles_StudentProfileId",
                        column: x => x.StudentProfileId,
                        principalTable: "StudentProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentProfileId = table.Column<int>(type: "int", nullable: false),
                    DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentDocuments_StudentProfiles_StudentProfileId",
                        column: x => x.StudentProfileId,
                        principalTable: "StudentProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TradeBatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExaminationBoardTradeId = table.Column<int>(type: "int", nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Session = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    MaxStudents = table.Column<int>(type: "int", nullable: true),
                    CurrentStudents = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TradeId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradeBatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TradeBatches_ExaminationBoardTrades_ExaminationBoardTradeId",
                        column: x => x.ExaminationBoardTradeId,
                        principalTable: "ExaminationBoardTrades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TradeBatches_Trades_TradeId",
                        column: x => x.TradeId,
                        principalTable: "Trades",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FacultyTrades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FacultyId = table.Column<int>(type: "int", nullable: false),
                    TradeId = table.Column<int>(type: "int", nullable: false),
                    AssignedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FacultyTrades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FacultyTrades_Faculties_FacultyId",
                        column: x => x.FacultyId,
                        principalTable: "Faculties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FacultyTrades_Trades_TradeId",
                        column: x => x.TradeId,
                        principalTable: "Trades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AttendanceRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentProfileId = table.Column<int>(type: "int", nullable: false),
                    TradeBatchId = table.Column<int>(type: "int", nullable: false),
                    MarkedByFacultyId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttendanceRecords_Faculties_MarkedByFacultyId",
                        column: x => x.MarkedByFacultyId,
                        principalTable: "Faculties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AttendanceRecords_StudentProfiles_StudentProfileId",
                        column: x => x.StudentProfileId,
                        principalTable: "StudentProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AttendanceRecords_TradeBatches_TradeBatchId",
                        column: x => x.TradeBatchId,
                        principalTable: "TradeBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConsumableUsages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConsumableId = table.Column<int>(type: "int", nullable: false),
                    FacultyId = table.Column<int>(type: "int", nullable: false),
                    TradeId = table.Column<int>(type: "int", nullable: false),
                    TradeBatchId = table.Column<int>(type: "int", nullable: false),
                    QuantityUsed = table.Column<int>(type: "int", nullable: false),
                    UsageDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumableUsages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumableUsages_Consumables_ConsumableId",
                        column: x => x.ConsumableId,
                        principalTable: "Consumables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumableUsages_Faculties_FacultyId",
                        column: x => x.FacultyId,
                        principalTable: "Faculties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumableUsages_TradeBatches_TradeBatchId",
                        column: x => x.TradeBatchId,
                        principalTable: "TradeBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumableUsages_Trades_TradeId",
                        column: x => x.TradeId,
                        principalTable: "Trades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FacultyAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FacultyId = table.Column<int>(type: "int", nullable: false),
                    TradeBatchId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FacultyAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FacultyAssignments_Faculties_FacultyId",
                        column: x => x.FacultyId,
                        principalTable: "Faculties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FacultyAssignments_TradeBatches_TradeBatchId",
                        column: x => x.TradeBatchId,
                        principalTable: "TradeBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentTrades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentProfileId = table.Column<int>(type: "int", nullable: false),
                    TradeBatchId = table.Column<int>(type: "int", nullable: false),
                    EnrollmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentTrades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentTrades_StudentProfiles_StudentProfileId",
                        column: x => x.StudentProfileId,
                        principalTable: "StudentProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentTrades_TradeBatches_TradeBatchId",
                        column: x => x.TradeBatchId,
                        principalTable: "TradeBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeedbacks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentTradeId = table.Column<int>(type: "int", nullable: false),
                    TrainingQualityRating = table.Column<int>(type: "int", nullable: false),
                    FacilityRating = table.Column<int>(type: "int", nullable: false),
                    InstructorRating = table.Column<int>(type: "int", nullable: false),
                    OverallRating = table.Column<int>(type: "int", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Suggestions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeedbackDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StudentProfileId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeedbacks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeedbacks_StudentProfiles_StudentProfileId",
                        column: x => x.StudentProfileId,
                        principalTable: "StudentProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentFeedbacks_StudentTrades_StudentTradeId",
                        column: x => x.StudentTradeId,
                        principalTable: "StudentTrades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Configurations",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "Description", "IsActive", "IsDeleted", "Key", "UpdatedAt", "UpdatedBy", "Value" },
                values: new object[] { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "The duration in minutes for which a generated OTP is valid.", true, false, "OtpExpiryInMinutes", null, null, "10" });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "Description", "GroupName", "IsDeleted", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(1181), 0, null, null, "Can view dashboard analytics", "Dashboard", false, "Dashboard.View", null, null },
                    { 2, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2161), 0, null, null, "Can view staff users", "User Management", false, "Users.View", null, null },
                    { 3, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2164), 0, null, null, "Can create staff users", "User Management", false, "Users.Create", null, null },
                    { 4, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2166), 0, null, null, "Can edit staff users", "User Management", false, "Users.Edit", null, null },
                    { 5, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2167), 0, null, null, "Can delete staff users", "User Management", false, "Users.Delete", null, null },
                    { 6, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2171), 0, null, null, "Can view roles", "Role Management", false, "Roles.View", null, null },
                    { 7, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2173), 0, null, null, "Can create roles", "Role Management", false, "Roles.Create", null, null },
                    { 8, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2174), 0, null, null, "Can edit roles", "Role Management", false, "Roles.Edit", null, null },
                    { 9, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2175), 0, null, null, "Can delete roles", "Role Management", false, "Roles.Delete", null, null },
                    { 10, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2177), 0, null, null, "Can manage role permissions", "Role Management", false, "Permissions.Manage", null, null },
                    { 11, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2179), 0, null, null, "Can view faculty", "Faculty Management", false, "Faculty.View", null, null },
                    { 12, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2180), 0, null, null, "Can create faculty", "Faculty Management", false, "Faculty.Create", null, null },
                    { 13, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2181), 0, null, null, "Can edit faculty", "Faculty Management", false, "Faculty.Edit", null, null },
                    { 14, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2182), 0, null, null, "Can delete faculty", "Faculty Management", false, "Faculty.Delete", null, null },
                    { 15, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2184), 0, null, null, "Can manage faculty assignments", "Faculty Management", false, "Faculty.ManageAssignments", null, null },
                    { 16, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2185), 0, null, null, "Can view students", "Student Management", false, "Students.View", null, null },
                    { 17, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2186), 0, null, null, "Can create students", "Student Management", false, "Students.Create", null, null },
                    { 18, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2188), 0, null, null, "Can edit students", "Student Management", false, "Students.Edit", null, null },
                    { 19, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2190), 0, null, null, "Can delete students", "Student Management", false, "Students.Delete", null, null },
                    { 20, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2191), 0, null, null, "Can bulk upload students", "Student Management", false, "Students.BulkUpload", null, null },
                    { 21, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2192), 0, null, null, "Can manage student enrollments", "Student Management", false, "Students.ManageEnrollments", null, null },
                    { 22, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2193), 0, null, null, "Can view boards", "Academic Setup", false, "Boards.View", null, null },
                    { 23, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2195), 0, null, null, "Can create boards", "Academic Setup", false, "Boards.Create", null, null },
                    { 24, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2196), 0, null, null, "Can edit boards", "Academic Setup", false, "Boards.Edit", null, null },
                    { 25, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2197), 0, null, null, "Can delete boards", "Academic Setup", false, "Boards.Delete", null, null },
                    { 26, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2250), 0, null, null, "Can assign trade to board", "Academic Setup", false, "Boards.AssignTradeToBoard", null, null },
                    { 27, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2252), 0, null, null, "Can show board trade list", "Academic Setup", false, "Boards.BoardTradeList", null, null },
                    { 28, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2253), 0, null, null, "Can view trades", "Academic Setup", false, "Trades.View", null, null },
                    { 29, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2254), 0, null, null, "Can create trades", "Academic Setup", false, "Trades.Create", null, null },
                    { 30, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2256), 0, null, null, "Can edit trades", "Academic Setup", false, "Trades.Edit", null, null },
                    { 31, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2257), 0, null, null, "Can delete trades", "Academic Setup", false, "Trades.Delete", null, null },
                    { 32, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2258), 0, null, null, "Can view batches", "Academic Setup", false, "Batches.View", null, null },
                    { 33, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2259), 0, null, null, "Can create batches", "Academic Setup", false, "Batches.Create", null, null },
                    { 34, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2277), 0, null, null, "Can edit batches", "Academic Setup", false, "Batches.Edit", null, null },
                    { 35, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2278), 0, null, null, "Can delete batches", "Academic Setup", false, "Batches.Delete", null, null },
                    { 36, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2279), 0, null, null, "Can view inventory", "Inventory", false, "Inventory.View", null, null },
                    { 37, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2281), 0, null, null, "Can create inventory items", "Inventory", false, "Inventory.Create", null, null },
                    { 38, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2282), 0, null, null, "Can edit inventory items", "Inventory", false, "Inventory.Edit", null, null },
                    { 39, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2283), 0, null, null, "Can delete inventory items", "Inventory", false, "Inventory.Delete", null, null },
                    { 40, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2284), 0, null, null, "Can add stock to inventory", "Inventory", false, "Inventory.AddStock", null, null },
                    { 41, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2286), 0, null, null, "Can record consumable usage", "Inventory", false, "Inventory.RecordUsage", null, null },
                    { 42, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2287), 0, null, null, "Can view usage reports", "Reports", false, "Reports.ViewUsage", null, null },
                    { 43, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2288), 0, null, null, "Can view attendance reports", "Reports", false, "Reports.ViewAttendance", null, null },
                    { 44, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2289), 0, null, null, "Can view fee transactions", "Fees", false, "Fees.View", null, null },
                    { 45, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2291), 0, null, null, "Can record payments", "Fees", false, "Fees.RecordPayment", null, null },
                    { 46, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2292), 0, null, null, "Can edit fee transactions", "Fees", false, "Fees.Edit", null, null },
                    { 47, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2293), 0, null, null, "Can delete fee transactions", "Fees", false, "Fees.Delete", null, null },
                    { 48, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2295), 0, null, null, "Can view student feedback", "Feedback", false, "Feedback.View", null, null },
                    { 49, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(2296), 0, null, null, "Can mark attendance", "Attendance", false, "Attendance.Mark", null, null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "IsDeleted", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, false, "SuperAdmin", null, null },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, false, "Admin", null, null },
                    { 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, false, "Faculty", null, null },
                    { 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, false, "Student", null, null }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "IsDeleted", "PermissionId", "RoleId", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(6958), 0, null, null, false, 1, 1, null, null },
                    { 2, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7881), 0, null, null, false, 2, 1, null, null },
                    { 3, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7884), 0, null, null, false, 3, 1, null, null },
                    { 4, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7884), 0, null, null, false, 4, 1, null, null },
                    { 5, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7885), 0, null, null, false, 5, 1, null, null },
                    { 6, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7885), 0, null, null, false, 6, 1, null, null },
                    { 7, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7886), 0, null, null, false, 7, 1, null, null },
                    { 8, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7887), 0, null, null, false, 8, 1, null, null },
                    { 9, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7887), 0, null, null, false, 9, 1, null, null },
                    { 10, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7888), 0, null, null, false, 10, 1, null, null },
                    { 11, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7888), 0, null, null, false, 11, 1, null, null },
                    { 12, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7889), 0, null, null, false, 12, 1, null, null },
                    { 13, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7890), 0, null, null, false, 13, 1, null, null },
                    { 14, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7891), 0, null, null, false, 14, 1, null, null },
                    { 15, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7891), 0, null, null, false, 15, 1, null, null },
                    { 16, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7892), 0, null, null, false, 16, 1, null, null },
                    { 17, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7893), 0, null, null, false, 17, 1, null, null },
                    { 18, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7893), 0, null, null, false, 18, 1, null, null },
                    { 19, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7894), 0, null, null, false, 19, 1, null, null },
                    { 20, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7894), 0, null, null, false, 20, 1, null, null },
                    { 21, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7895), 0, null, null, false, 21, 1, null, null },
                    { 22, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7895), 0, null, null, false, 22, 1, null, null },
                    { 23, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7896), 0, null, null, false, 23, 1, null, null },
                    { 24, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7896), 0, null, null, false, 24, 1, null, null },
                    { 25, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7897), 0, null, null, false, 25, 1, null, null },
                    { 26, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7898), 0, null, null, false, 26, 1, null, null },
                    { 27, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7898), 0, null, null, false, 27, 1, null, null },
                    { 28, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7899), 0, null, null, false, 28, 1, null, null },
                    { 29, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7899), 0, null, null, false, 29, 1, null, null },
                    { 30, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7900), 0, null, null, false, 30, 1, null, null },
                    { 31, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7900), 0, null, null, false, 31, 1, null, null },
                    { 32, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7901), 0, null, null, false, 32, 1, null, null },
                    { 33, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7901), 0, null, null, false, 33, 1, null, null },
                    { 34, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7902), 0, null, null, false, 34, 1, null, null },
                    { 35, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7902), 0, null, null, false, 35, 1, null, null },
                    { 36, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7903), 0, null, null, false, 36, 1, null, null },
                    { 37, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7903), 0, null, null, false, 37, 1, null, null },
                    { 38, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7904), 0, null, null, false, 38, 1, null, null },
                    { 39, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7921), 0, null, null, false, 39, 1, null, null },
                    { 40, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7921), 0, null, null, false, 40, 1, null, null },
                    { 41, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7922), 0, null, null, false, 41, 1, null, null },
                    { 42, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7923), 0, null, null, false, 42, 1, null, null },
                    { 43, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7923), 0, null, null, false, 43, 1, null, null },
                    { 44, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7924), 0, null, null, false, 44, 1, null, null },
                    { 45, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7924), 0, null, null, false, 45, 1, null, null },
                    { 46, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7925), 0, null, null, false, 46, 1, null, null },
                    { 47, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7925), 0, null, null, false, 47, 1, null, null },
                    { 48, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7926), 0, null, null, false, 48, 1, null, null },
                    { 49, new DateTime(2025, 8, 23, 14, 23, 21, 716, DateTimeKind.Utc).AddTicks(7926), 0, null, null, false, 49, 1, null, null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "Email", "IsActive", "IsDeleted", "IsEmailVerified", "IsPhoneVerified", "LastLoginAt", "Name", "OtpCode", "OtpExpiry", "OtpType", "PasswordHash", "PhoneNumber", "ProfilePicture", "RefreshToken", "RefreshTokenExpiry", "RoleId", "UpdatedAt", "UpdatedBy" },
                values: new object[] { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, null, "waqar.hussain.keeryo@gmail.com", true, false, true, true, null, "Waqar Hussain", null, null, null, "Z0P10/8Fmb84OfO+aBwxtD7TSwKtEu/wgfbmpncfMO9w5oHuywuPLK5gAwfkRluK", "+923022900449", null, null, null, 1, null, null });

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRecords_MarkedByFacultyId",
                table: "AttendanceRecords",
                column: "MarkedByFacultyId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRecords_StudentProfileId",
                table: "AttendanceRecords",
                column: "StudentProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRecords_TradeBatchId",
                table: "AttendanceRecords",
                column: "TradeBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_StudentUserId",
                table: "AuditLogs",
                column: "StudentUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Configurations_Key",
                table: "Configurations",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Consumables_Name",
                table: "Consumables",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableUsages_ConsumableId",
                table: "ConsumableUsages",
                column: "ConsumableId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableUsages_FacultyId",
                table: "ConsumableUsages",
                column: "FacultyId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableUsages_TradeBatchId",
                table: "ConsumableUsages",
                column: "TradeBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableUsages_TradeId",
                table: "ConsumableUsages",
                column: "TradeId");

            migrationBuilder.CreateIndex(
                name: "IX_ExaminationBoards_Name",
                table: "ExaminationBoards",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExaminationBoardTrades_ExaminationBoardId_TradeId",
                table: "ExaminationBoardTrades",
                columns: new[] { "ExaminationBoardId", "TradeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExaminationBoardTrades_TradeId",
                table: "ExaminationBoardTrades",
                column: "TradeId");

            migrationBuilder.CreateIndex(
                name: "IX_Faculties_CNIC",
                table: "Faculties",
                column: "CNIC",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Faculties_EmployeeId",
                table: "Faculties",
                column: "EmployeeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Faculties_UserId",
                table: "Faculties",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FacultyAssignments_FacultyId",
                table: "FacultyAssignments",
                column: "FacultyId");

            migrationBuilder.CreateIndex(
                name: "IX_FacultyAssignments_TradeBatchId",
                table: "FacultyAssignments",
                column: "TradeBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_FacultyTrades_FacultyId_TradeId",
                table: "FacultyTrades",
                columns: new[] { "FacultyId", "TradeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FacultyTrades_TradeId",
                table: "FacultyTrades",
                column: "TradeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeTransactions_StudentProfileId",
                table: "FeeTransactions",
                column: "StudentProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleId",
                table: "RolePermissions",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentDocuments_StudentProfileId",
                table: "StudentDocuments",
                column: "StudentProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeedbacks_StudentProfileId",
                table: "StudentFeedbacks",
                column: "StudentProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeedbacks_StudentTradeId",
                table: "StudentFeedbacks",
                column: "StudentTradeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentProfiles_CNIC",
                table: "StudentProfiles",
                column: "CNIC",
                unique: true,
                filter: "[CNIC] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_StudentProfiles_GRNumber",
                table: "StudentProfiles",
                column: "GRNumber",
                unique: true,
                filter: "[GRNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_StudentProfiles_StudentUserId",
                table: "StudentProfiles",
                column: "StudentUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentTrades_StudentProfileId_TradeBatchId",
                table: "StudentTrades",
                columns: new[] { "StudentProfileId", "TradeBatchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentTrades_TradeBatchId",
                table: "StudentTrades",
                column: "TradeBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentUsers_Email",
                table: "StudentUsers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentUsers_PhoneNumber",
                table: "StudentUsers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TradeBatches_ExaminationBoardTradeId_BatchNumber_Session",
                table: "TradeBatches",
                columns: new[] { "ExaminationBoardTradeId", "BatchNumber", "Session" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TradeBatches_TradeId",
                table: "TradeBatches",
                column: "TradeId");

            migrationBuilder.CreateIndex(
                name: "IX_Trades_Name",
                table: "Trades",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_PhoneNumber",
                table: "Users",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AttendanceRecords");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "Configurations");

            migrationBuilder.DropTable(
                name: "ConsumableUsages");

            migrationBuilder.DropTable(
                name: "FacultyAssignments");

            migrationBuilder.DropTable(
                name: "FacultyTrades");

            migrationBuilder.DropTable(
                name: "FeeTransactions");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "StudentDocuments");

            migrationBuilder.DropTable(
                name: "StudentFeedbacks");

            migrationBuilder.DropTable(
                name: "Consumables");

            migrationBuilder.DropTable(
                name: "Faculties");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "StudentTrades");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "StudentProfiles");

            migrationBuilder.DropTable(
                name: "TradeBatches");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "StudentUsers");

            migrationBuilder.DropTable(
                name: "ExaminationBoardTrades");

            migrationBuilder.DropTable(
                name: "ExaminationBoards");

            migrationBuilder.DropTable(
                name: "Trades");
        }
    }
}

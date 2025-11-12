using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _111316118.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    PatientId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Birthday = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.PatientId);
                });

            migrationBuilder.CreateTable(
                name: "Bloodtest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PatientName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PatientId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    GlucoseLevel = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SystolicPressure = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiastolicPressure = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Hemoglobin = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WhiteBloodCellCount = table.Column<int>(type: "int", nullable: false),
                    RedBloodCellCount = table.Column<int>(type: "int", nullable: false),
                    PlateletCount = table.Column<int>(type: "int", nullable: false),
                    MeanCorpuscularVolume = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Hematocrit = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bloodtest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bloodtest_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Urinetest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PatientName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PatientId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Creatinine = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UricAcid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BloodUreaNitrogen = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SGOT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SGPT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SexuallyTransmittedDisease = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urinetest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Urinetest_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bloodtest_PatientId",
                table: "Bloodtest",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Urinetest_PatientId",
                table: "Urinetest",
                column: "PatientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bloodtest");

            migrationBuilder.DropTable(
                name: "Urinetest");

            migrationBuilder.DropTable(
                name: "Patients");
        }
    }
}

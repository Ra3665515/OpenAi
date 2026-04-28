using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    public partial class AddCandidateRanking : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CandidateRankings",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    JobId = table.Column<int>(nullable: false),

                    UserId = table.Column<int>(nullable: false),

                    QuickScore = table.Column<int>(nullable: false),

                    AiScore = table.Column<int>(nullable: false),

                    FinalScore = table.Column<double>(nullable: false),

                    MatchLevel = table.Column<string>(nullable: false),

                    Explanation = table.Column<string>(nullable: false),

                    MissingSkillsJson = table.Column<string>(nullable: false),

                    StrengthsJson = table.Column<string>(nullable: false),

                    CreatedOn = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CandidateRankings", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CandidateRankings");
        }
    }
}
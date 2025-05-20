using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymRanker.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "lift_stats",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    sex = table.Column<string>(type: "TEXT", nullable: true),
                    age = table.Column<decimal>(type: "TEXT", nullable: true),
                    bodyweight_kg = table.Column<decimal>(type: "TEXT", nullable: true),
                    squat_kg = table.Column<decimal>(type: "TEXT", nullable: true),
                    bench_kg = table.Column<decimal>(type: "TEXT", nullable: true),
                    deadlift_kg = table.Column<decimal>(type: "TEXT", nullable: true),
                    total_kg = table.Column<decimal>(type: "TEXT", nullable: true),
                    wilks = table.Column<decimal>(type: "TEXT", nullable: true),
                    ipf_points = table.Column<decimal>(type: "TEXT", nullable: true),
                    country = table.Column<string>(type: "TEXT", nullable: true),
                    federation = table.Column<string>(type: "TEXT", nullable: true),
                    meet_date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lift_stats", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "lift_stats");
        }
    }
}

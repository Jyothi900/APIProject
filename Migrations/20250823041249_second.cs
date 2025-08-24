using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIProject.Migrations
{
    /// <inheritdoc />
    public partial class second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyIndustry_Companies_CompanyId",
                table: "CompanyIndustry");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyIndustry_Industries_IndustryId",
                table: "CompanyIndustry");

            migrationBuilder.RenameColumn(
                name: "IndustryId",
                table: "CompanyIndustry",
                newName: "IndustriesIndustryId");

            migrationBuilder.RenameColumn(
                name: "CompanyId",
                table: "CompanyIndustry",
                newName: "CompaniesCompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyIndustry_IndustryId",
                table: "CompanyIndustry",
                newName: "IX_CompanyIndustry_IndustriesIndustryId");

            migrationBuilder.CreateTable(
                name: "CompanyIndustries",
                columns: table => new
                {
                    CompanyId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IndustryId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyIndustries", x => new { x.CompanyId, x.IndustryId });
                    table.ForeignKey(
                        name: "FK_CompanyIndustries_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CompanyIndustries_Industries_IndustryId",
                        column: x => x.IndustryId,
                        principalTable: "Industries",
                        principalColumn: "IndustryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyIndustries_IndustryId",
                table: "CompanyIndustries",
                column: "IndustryId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyIndustry_Companies_CompaniesCompanyId",
                table: "CompanyIndustry",
                column: "CompaniesCompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyIndustry_Industries_IndustriesIndustryId",
                table: "CompanyIndustry",
                column: "IndustriesIndustryId",
                principalTable: "Industries",
                principalColumn: "IndustryId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyIndustry_Companies_CompaniesCompanyId",
                table: "CompanyIndustry");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyIndustry_Industries_IndustriesIndustryId",
                table: "CompanyIndustry");

            migrationBuilder.DropTable(
                name: "CompanyIndustries");

            migrationBuilder.RenameColumn(
                name: "IndustriesIndustryId",
                table: "CompanyIndustry",
                newName: "IndustryId");

            migrationBuilder.RenameColumn(
                name: "CompaniesCompanyId",
                table: "CompanyIndustry",
                newName: "CompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyIndustry_IndustriesIndustryId",
                table: "CompanyIndustry",
                newName: "IX_CompanyIndustry_IndustryId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyIndustry_Companies_CompanyId",
                table: "CompanyIndustry",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyIndustry_Industries_IndustryId",
                table: "CompanyIndustry",
                column: "IndustryId",
                principalTable: "Industries",
                principalColumn: "IndustryId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Irrigacao.Api.Infra.Data.Migrations
{
    public partial class CriarIrrigacoes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Irrigacoes",
                schema: "dbo",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPublico = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Identificacao = table.Column<string>(
                        type: "nvarchar(400)",
                        maxLength: 400,
                        nullable: false
                    ),
                    ChaveComparacao = table.Column<string>(
                        type: "nvarchar(400)",
                        maxLength: 400,
                        nullable: false
                    ),
                    EstadoCadastral = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: false
                    ),
                    UltimaMovimentacao = table.Column<DateTimeOffset>(
                        type: "datetimeoffset",
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Irrigacoes", x => x.Id);
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Irrigacoes_ContaId_ChaveComparacao",
                schema: "dbo",
                table: "Irrigacoes",
                columns: new[] { "ContaId", "ChaveComparacao" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_Irrigacoes_IdPublico",
                schema: "dbo",
                table: "Irrigacoes",
                column: "IdPublico",
                unique: true
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Irrigacoes", schema: "dbo");
        }
    }
}

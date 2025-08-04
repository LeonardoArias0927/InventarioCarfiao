using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class addscoresurveys : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "score1",
                schema: "P",
                table: "Surveys",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "score2",
                schema: "P",
                table: "Surveys",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.Sql(@"
        UPDATE P.Surveys
        SET score1 = 'Nada probable', score2 = 'Muy probable'
        WHERE QuestionText = '¿Qué tan probable es que recomiendes a Carfiao a un amigo o familiar?';

        UPDATE P.Surveys
        SET score1 = 'Muy mala', score2 = 'Muy buena'
        WHERE QuestionText = '¿Cómo calificas la atención y servicio brindados por nuestros asesores?';

        UPDATE P.Surveys
        SET score1 = 'Totalmente en desacuerdo', score2 = 'Totalmente de acuerdo'
        WHERE Id = '3';
    ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "score1",
                schema: "P",
                table: "Surveys");

            migrationBuilder.DropColumn(
                name: "score2",
                schema: "P",
                table: "Surveys");
        }
    }
}

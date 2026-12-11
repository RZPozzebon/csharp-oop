using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetShopRods.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjusteModelo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Produto_FormaPagamento_FormaPagametoId",
                table: "Produto");

            migrationBuilder.DropForeignKey(
                name: "FK_Servico_FormaPagamento_FormaPagametoId",
                table: "Servico");

            migrationBuilder.DropIndex(
                name: "IX_Servico_FormaPagametoId",
                table: "Servico");

            migrationBuilder.DropIndex(
                name: "IX_Produto_FormaPagametoId",
                table: "Produto");

            migrationBuilder.DropColumn(
                name: "FormaPagametoId",
                table: "Servico");

            migrationBuilder.DropColumn(
                name: "IdFormaPagamento",
                table: "Servico");

            migrationBuilder.DropColumn(
                name: "FormaPagametoId",
                table: "Produto");

            migrationBuilder.DropColumn(
                name: "IdFormaPagamento",
                table: "Produto");

            migrationBuilder.AlterColumn<decimal>(
                name: "Valor",
                table: "Servico",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            // date -> interval não tem conversão no PostgreSQL: recria a coluna
            migrationBuilder.DropColumn(
                name: "TempoServico",
                table: "Servico");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "TempoServico",
                table: "Servico",
                type: "interval",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Valor",
                table: "Produto",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataNascimento",
                table: "Pessoa",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<decimal>(
                name: "Salario",
                table: "Funcionario",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.CreateIndex(
                name: "IX_Pessoa_Cpf",
                table: "Pessoa",
                column: "Cpf",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pessoa_Cpf",
                table: "Pessoa");

            migrationBuilder.AlterColumn<decimal>(
                name: "Valor",
                table: "Servico",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.DropColumn(
                name: "TempoServico",
                table: "Servico");

            migrationBuilder.AddColumn<DateOnly>(
                name: "TempoServico",
                table: "Servico",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FormaPagametoId",
                table: "Servico",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdFormaPagamento",
                table: "Servico",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<decimal>(
                name: "Valor",
                table: "Produto",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AddColumn<int>(
                name: "FormaPagametoId",
                table: "Produto",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdFormaPagamento",
                table: "Produto",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DataNascimento",
                table: "Pessoa",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<decimal>(
                name: "Salario",
                table: "Funcionario",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.CreateIndex(
                name: "IX_Servico_FormaPagametoId",
                table: "Servico",
                column: "FormaPagametoId");

            migrationBuilder.CreateIndex(
                name: "IX_Produto_FormaPagametoId",
                table: "Produto",
                column: "FormaPagametoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Produto_FormaPagamento_FormaPagametoId",
                table: "Produto",
                column: "FormaPagametoId",
                principalTable: "FormaPagamento",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Servico_FormaPagamento_FormaPagametoId",
                table: "Servico",
                column: "FormaPagametoId",
                principalTable: "FormaPagamento",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

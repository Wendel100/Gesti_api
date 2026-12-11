using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gesti_api.Migrations;

/// <inheritdoc />
public partial class _20261210235154_gestidb : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "EmprestimoHistoricos",
            columns: table => new
            {
                Cod_Historico = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Serie = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Telefone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Endereco = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Setor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DataEmprestimo = table.Column<DateTime>(type: "datetime2", nullable: false),
                DataDevolucao = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EmprestimoHistoricos", x => x.Cod_Historico);
            });

        migrationBuilder.CreateTable(
            name: "Equipamento",
            columns: table => new
            {
                Cod_Equip = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Modelo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Serie = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Equipamento", x => x.Cod_Equip);
            });

        migrationBuilder.CreateTable(
            name: "EquipamentoDisponivel",
            columns: table => new
            {
                Cod_Disponivel = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Modelo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Serie = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Ativo = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EquipamentoDisponivel", x => x.Cod_Disponivel);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Cod_Usuario = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Telefone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Setor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DataTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                EquipamentoCod_Equip = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Cod_Usuario);
                table.ForeignKey(
                    name: "FK_Users_Equipamento_EquipamentoCod_Equip",
                    column: x => x.EquipamentoCod_Equip,
                    principalTable: "Equipamento",
                    principalColumn: "Cod_Equip");
            });

        migrationBuilder.CreateTable(
            name: "Emprestimo",
            columns: table => new
            {
                Cod_Emprestimo = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Serie = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Telefone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Endereco = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Setor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DataEmprestimo = table.Column<DateTime>(type: "datetime2", nullable: false),
                DataDevolucao = table.Column<DateTime>(type: "datetime2", nullable: true),
                EquipamentoDispCod_Disponivel = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Emprestimo", x => x.Cod_Emprestimo);
                table.ForeignKey(
                    name: "FK_Emprestimo_EquipamentoDisponivel_EquipamentoDispCod_Disponivel",
                    column: x => x.EquipamentoDispCod_Disponivel,
                    principalTable: "EquipamentoDisponivel",
                    principalColumn: "Cod_Disponivel");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Emprestimo_EquipamentoDispCod_Disponivel",
            table: "Emprestimo",
            column: "EquipamentoDispCod_Disponivel");

        migrationBuilder.CreateIndex(
            name: "IX_Users_EquipamentoCod_Equip",
            table: "Users",
            column: "EquipamentoCod_Equip");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Emprestimo");

        migrationBuilder.DropTable(
            name: "EmprestimoHistoricos");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "EquipamentoDisponivel");

        migrationBuilder.DropTable(
            name: "Equipamento");
    }
}

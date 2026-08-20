using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TorqueOS_Infra.Migrations
{
    /// <inheritdoc />
    public partial class AddSecurityAndAuthEnhancements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Acesso_Usuario_ID_Usuario1",
                table: "Acesso");

            migrationBuilder.DropColumn(
                name: "Dt_Acesso",
                table: "Acesso");

            migrationBuilder.RenameColumn(
                name: "Senha",
                table: "Usuario",
                newName: "TokenRecuperacaoExpiracao");

            migrationBuilder.RenameColumn(
                name: "Hr_Acesso",
                table: "Acesso",
                newName: "DataHoraAcesso");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Ultimo_Login",
                table: "Usuario",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Usuario",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Usuario",
                type: "TEXT",
                maxLength: 150,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Ativo",
                table: "Usuario",
                type: "INTEGER",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BloqueioAte",
                table: "Usuario",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Usuario",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCadastro",
                table: "Usuario",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Perfil",
                table: "Usuario",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SenhaHash",
                table: "Usuario",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TentativasFalhas",
                table: "Usuario",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TokenRecuperacao",
                table: "Usuario",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Cliente",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Contato",
                table: "Cliente",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailTentativa",
                table: "Acesso",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoFalha",
                table: "Acesso",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Sucesso",
                table: "Acesso",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "UserAgent",
                table: "Acesso",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Email",
                table: "Usuario",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Acesso_Usuario_ID_Usuario1",
                table: "Acesso",
                column: "ID_Usuario1",
                principalTable: "Usuario",
                principalColumn: "ID_Usuario",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Acesso_Usuario_ID_Usuario1",
                table: "Acesso");

            migrationBuilder.DropIndex(
                name: "IX_Usuario_Email",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "BloqueioAte",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "DataCadastro",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "Perfil",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "SenhaHash",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "TentativasFalhas",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "TokenRecuperacao",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "EmailTentativa",
                table: "Acesso");

            migrationBuilder.DropColumn(
                name: "MotivoFalha",
                table: "Acesso");

            migrationBuilder.DropColumn(
                name: "Sucesso",
                table: "Acesso");

            migrationBuilder.DropColumn(
                name: "UserAgent",
                table: "Acesso");

            migrationBuilder.RenameColumn(
                name: "TokenRecuperacaoExpiracao",
                table: "Usuario",
                newName: "Senha");

            migrationBuilder.RenameColumn(
                name: "DataHoraAcesso",
                table: "Acesso",
                newName: "Hr_Acesso");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Ultimo_Login",
                table: "Usuario",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Usuario",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Usuario",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<bool>(
                name: "Ativo",
                table: "Usuario",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Cliente",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Contato",
                table: "Cliente",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AddColumn<DateOnly>(
                name: "Dt_Acesso",
                table: "Acesso",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddForeignKey(
                name: "FK_Acesso_Usuario_ID_Usuario1",
                table: "Acesso",
                column: "ID_Usuario1",
                principalTable: "Usuario",
                principalColumn: "ID_Usuario");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace authAPI.Migrations
{
    /// <inheritdoc />
    public partial class TechnicalHardening : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM [Funcionarios] WHERE LEN([Name]) > 320)
                    THROW 51000, 'Existem emails de funcionários com mais de 320 caracteres.', 1;
                IF EXISTS (SELECT [Name] FROM [Funcionarios] GROUP BY [Name] HAVING COUNT(*) > 1)
                    THROW 51000, 'Existem emails de funcionários duplicados. Corrija-os antes da migration.', 1;
                IF EXISTS (SELECT 1 FROM [Salas] WHERE LEN([SalaName]) > 100)
                    THROW 51000, 'Existem nomes de salas com mais de 100 caracteres.', 1;
                IF EXISTS (SELECT [SalaName] FROM [Salas] GROUP BY [SalaName] HAVING COUNT(*) > 1)
                    THROW 51000, 'Existem nomes de salas duplicados. Corrija-os antes da migration.', 1;
                IF EXISTS (SELECT 1 FROM [Notebooks] WHERE LEN([Patrimonio]) > 100)
                    THROW 51000, 'Existem patrimônios de notebooks com mais de 100 caracteres.', 1;
                IF EXISTS (SELECT [Patrimonio] FROM [Notebooks] WHERE [Patrimonio] IS NOT NULL GROUP BY [Patrimonio] HAVING COUNT(*) > 1)
                    THROW 51000, 'Existem patrimônios de notebooks duplicados. Corrija-os antes da migration.', 1;
                IF EXISTS (SELECT 1 FROM [DispositivosDiversos] WHERE LEN([Patrimonio]) > 100)
                    THROW 51000, 'Existem patrimônios de dispositivos com mais de 100 caracteres.', 1;
                IF EXISTS (SELECT [Patrimonio] FROM [DispositivosDiversos] GROUP BY [Patrimonio] HAVING COUNT(*) > 1)
                    THROW 51000, 'Existem patrimônios de dispositivos duplicados. Corrija-os antes da migration.', 1;
                IF EXISTS (SELECT 1 FROM [Tokens] WHERE LEN([Token]) > 64)
                    THROW 51000, 'Existem tokens incompatíveis com o armazenamento seguro de hash.', 1;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                table: "Tokens",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "SalaName",
                table: "Salas",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "TokenHash",
                table: "RefreshTokens",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "NotebookPatrimonio",
                table: "NotebooksAgendamentos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FuncionarioName",
                table: "NotebooksAgendamentos",
                type: "nvarchar(320)",
                maxLength: 320,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Patrimonio",
                table: "Notebooks",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Funcionarios",
                type: "nvarchar(320)",
                maxLength: 320,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Patrimonio",
                table: "DispositivosDiversos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "NomeSala",
                table: "DiasBloqueados",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Patrimonio",
                table: "AgendamentosDispositivosDiversos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "EmailFuncionario",
                table: "AgendamentosDispositivosDiversos",
                type: "nvarchar(320)",
                maxLength: 320,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "SalaName",
                table: "Agendamentos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FuncionarioName",
                table: "Agendamentos",
                type: "nvarchar(320)",
                maxLength: 320,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Tokens_UserId_Purpose_IsExpired_Id",
                table: "Tokens",
                columns: new[] { "UserId", "Purpose", "IsExpired", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Salas_SalaName",
                table: "Salas",
                column: "SalaName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotebooksAgendamentos_FuncionarioName_Ativo_Data",
                table: "NotebooksAgendamentos",
                columns: new[] { "FuncionarioName", "Ativo", "Data" });

            migrationBuilder.CreateIndex(
                name: "IX_NotebooksAgendamentos_NotebookPatrimonio_Ativo_Data_DataEntrega",
                table: "NotebooksAgendamentos",
                columns: new[] { "NotebookPatrimonio", "Ativo", "Data", "DataEntrega" });

            migrationBuilder.CreateIndex(
                name: "IX_Notebooks_Patrimonio",
                table: "Notebooks",
                column: "Patrimonio",
                unique: true,
                filter: "[Patrimonio] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Funcionarios_Name",
                table: "Funcionarios",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DispositivosDiversos_Patrimonio",
                table: "DispositivosDiversos",
                column: "Patrimonio",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DiasBloqueados_NomeSala_Ativo_Data_DataFim",
                table: "DiasBloqueados",
                columns: new[] { "NomeSala", "Ativo", "Data", "DataFim" });

            migrationBuilder.CreateIndex(
                name: "IX_AgendamentosDispositivosDiversos_EmailFuncionario_Ativo_Data",
                table: "AgendamentosDispositivosDiversos",
                columns: new[] { "EmailFuncionario", "Ativo", "Data" });

            migrationBuilder.CreateIndex(
                name: "IX_AgendamentosDispositivosDiversos_Patrimonio_Data_Ativo_HorarioInicio_HorarioFim",
                table: "AgendamentosDispositivosDiversos",
                columns: new[] { "Patrimonio", "Data", "Ativo", "HorarioInicio", "HorarioFim" });

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_FuncionarioName_Ativo_Data",
                table: "Agendamentos",
                columns: new[] { "FuncionarioName", "Ativo", "Data" });

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_SalaName_Data_Ativo_HorarioInicio_HorarioTermino",
                table: "Agendamentos",
                columns: new[] { "SalaName", "Data", "Ativo", "HorarioInicio", "HorarioTermino" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tokens_UserId_Purpose_IsExpired_Id",
                table: "Tokens");

            migrationBuilder.DropIndex(
                name: "IX_Salas_SalaName",
                table: "Salas");

            migrationBuilder.DropIndex(
                name: "IX_NotebooksAgendamentos_FuncionarioName_Ativo_Data",
                table: "NotebooksAgendamentos");

            migrationBuilder.DropIndex(
                name: "IX_NotebooksAgendamentos_NotebookPatrimonio_Ativo_Data_DataEntrega",
                table: "NotebooksAgendamentos");

            migrationBuilder.DropIndex(
                name: "IX_Notebooks_Patrimonio",
                table: "Notebooks");

            migrationBuilder.DropIndex(
                name: "IX_Funcionarios_Name",
                table: "Funcionarios");

            migrationBuilder.DropIndex(
                name: "IX_DispositivosDiversos_Patrimonio",
                table: "DispositivosDiversos");

            migrationBuilder.DropIndex(
                name: "IX_DiasBloqueados_NomeSala_Ativo_Data_DataFim",
                table: "DiasBloqueados");

            migrationBuilder.DropIndex(
                name: "IX_AgendamentosDispositivosDiversos_EmailFuncionario_Ativo_Data",
                table: "AgendamentosDispositivosDiversos");

            migrationBuilder.DropIndex(
                name: "IX_AgendamentosDispositivosDiversos_Patrimonio_Data_Ativo_HorarioInicio_HorarioFim",
                table: "AgendamentosDispositivosDiversos");

            migrationBuilder.DropIndex(
                name: "IX_Agendamentos_FuncionarioName_Ativo_Data",
                table: "Agendamentos");

            migrationBuilder.DropIndex(
                name: "IX_Agendamentos_SalaName_Data_Ativo_HorarioInicio_HorarioTermino",
                table: "Agendamentos");

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                table: "Tokens",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "SalaName",
                table: "Salas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "TokenHash",
                table: "RefreshTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "NotebookPatrimonio",
                table: "NotebooksAgendamentos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "FuncionarioName",
                table: "NotebooksAgendamentos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(320)",
                oldMaxLength: 320);

            migrationBuilder.AlterColumn<string>(
                name: "Patrimonio",
                table: "Notebooks",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Funcionarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(320)",
                oldMaxLength: 320);

            migrationBuilder.AlterColumn<string>(
                name: "Patrimonio",
                table: "DispositivosDiversos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "NomeSala",
                table: "DiasBloqueados",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Patrimonio",
                table: "AgendamentosDispositivosDiversos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "EmailFuncionario",
                table: "AgendamentosDispositivosDiversos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(320)",
                oldMaxLength: 320);

            migrationBuilder.AlterColumn<string>(
                name: "SalaName",
                table: "Agendamentos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "FuncionarioName",
                table: "Agendamentos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(320)",
                oldMaxLength: 320);
        }
    }
}

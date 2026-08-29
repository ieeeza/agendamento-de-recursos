IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Agendamentos] (
    [Id] int NOT NULL IDENTITY,
    [Ativo] bit NOT NULL,
    [Data] date NOT NULL,
    [Descricao] nvarchar(max) NOT NULL,
    [FuncionarioName] nvarchar(max) NOT NULL,
    [HorarioInicio] time NOT NULL,
    [HorarioTermino] time NOT NULL,
    [SalaName] nvarchar(max) NOT NULL,
    [Som] bit NOT NULL,
    CONSTRAINT [PK_Agendamentos] PRIMARY KEY ([Id])
);

CREATE TABLE [Alertas] (
    [Id] int NOT NULL IDENTITY,
    [CriadoEm] datetime2 NOT NULL,
    [CriadoPor] nvarchar(max) NOT NULL,
    [Mensagem] nvarchar(max) NOT NULL,
    [Titulo] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Alertas] PRIMARY KEY ([Id])
);

CREATE TABLE [Funcionarios] (
    [Id] int NOT NULL IDENTITY,
    [ADM] bit NOT NULL,
    [Ativo] bit NOT NULL,
    [DataAlteracao] datetime2 NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    [EmailVerified] bit NOT NULL,
    [Funcao] nvarchar(max) NULL,
    [LastVerify] datetime2 NULL,
    [Name] nvarchar(max) NOT NULL,
    [Password] nvarchar(max) NOT NULL,
    [Token] nvarchar(max) NULL,
    [TokenExpiration] datetime2 NULL,
    CONSTRAINT [PK_Funcionarios] PRIMARY KEY ([Id])
);

CREATE TABLE [Notebooks] (
    [Id] int NOT NULL IDENTITY,
    [Disponivel] bit NOT NULL,
    [Model] nvarchar(max) NULL,
    [Observacao] nvarchar(max) NULL,
    [Patrimonio] nvarchar(max) NULL,
    CONSTRAINT [PK_Notebooks] PRIMARY KEY ([Id])
);

CREATE TABLE [NotebooksAgendamentos] (
    [Id] int NOT NULL IDENTITY,
    [Ativo] bit NOT NULL,
    [Data] date NOT NULL,
    [DataEntrega] date NULL,
    [Descricao] nvarchar(max) NOT NULL,
    [DiaTodo] bit NOT NULL,
    [FuncionarioName] nvarchar(max) NOT NULL,
    [HorarioInicio] time NULL,
    [HorarioTermino] time NULL,
    [NotebookPatrimonio] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_NotebooksAgendamentos] PRIMARY KEY ([Id])
);

CREATE TABLE [Requisicoes] (
    [Id] int NOT NULL IDENTITY,
    [DateCreate] datetime2 NOT NULL,
    [DateLastChange] datetime2 NOT NULL,
    [Descricao] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [Reply] bit NOT NULL,
    [Sala] nvarchar(max) NULL,
    [Status] bit NOT NULL,
    [Titulo] nvarchar(max) NULL,
    [Upvotes] int NOT NULL,
    CONSTRAINT [PK_Requisicoes] PRIMARY KEY ([Id])
);

CREATE TABLE [Salas] (
    [Id] int NOT NULL IDENTITY,
    [DataAlteracao] datetime2 NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    [SalaDescription] nvarchar(max) NOT NULL,
    [SalaName] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Salas] PRIMARY KEY ([Id])
);

CREATE TABLE [Upvote] (
    [Id] int NOT NULL IDENTITY,
    [ItemId] int NOT NULL,
    [UserId] int NOT NULL,
    CONSTRAINT [PK_Upvote] PRIMARY KEY ([Id])
);

CREATE TABLE [RefreshTokens] (
    [Id] int NOT NULL IDENTITY,
    [CreatedAt] datetime2 NOT NULL,
    [ExpiresAt] datetime2 NOT NULL,
    [FuncionarioId] int NOT NULL,
    [ReasonRevoked] nvarchar(max) NULL,
    [ReplacedByTokenId] int NULL,
    [Revoked] bit NOT NULL,
    [RevokedAt] datetime2 NULL,
    [TokenHash] nvarchar(450) NOT NULL,
    [Used] bit NOT NULL,
    [UsedAt] datetime2 NULL,
    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RefreshTokens_Funcionarios_FuncionarioId] FOREIGN KEY ([FuncionarioId]) REFERENCES [Funcionarios] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_RefreshTokens_RefreshTokens_ReplacedByTokenId] FOREIGN KEY ([ReplacedByTokenId]) REFERENCES [RefreshTokens] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_RefreshTokens_FuncionarioId] ON [RefreshTokens] ([FuncionarioId]);

CREATE INDEX [IX_RefreshTokens_ReplacedByTokenId] ON [RefreshTokens] ([ReplacedByTokenId]);

CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [RefreshTokens] ([TokenHash]) WHERE [TokenHash] IS NOT NULL;

CREATE UNIQUE INDEX [IX_Upvote_UserId_ItemId] ON [Upvote] ([UserId], [ItemId]) WHERE [UserId] IS NOT NULL AND [ItemId] IS NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260426000000_InitialCreate', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [DiasBloqueados] (
    [Id] int NOT NULL IDENTITY,
    [NomeSala] nvarchar(max) NOT NULL,
    [Data] date NOT NULL,
    [DataFim] date NOT NULL,
    [Motivo] nvarchar(max) NOT NULL,
    [Ativo] bit NOT NULL,
    [CriadoPor] nvarchar(max) NOT NULL,
    [CriadoEm] datetime2 NOT NULL,
    CONSTRAINT [PK_DiasBloqueados] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260427114517_AtualizarTabelaDiasBloqueados', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [AgendamentosSalaDesejados] (
    [Id] int NOT NULL IDENTITY,
    [FuncionarioName] nvarchar(max) NOT NULL,
    [Sala] nvarchar(max) NOT NULL,
    [Data] date NOT NULL,
    [Inicio] time NOT NULL,
    [Fim] time NOT NULL,
    [Descricao] nvarchar(150) NOT NULL,
    [Som] bit NOT NULL,
    [Ativo] bit NOT NULL,
    [CriadoEm] datetime2 NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_AgendamentosSalaDesejados] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260504160359_AdicionarTabelaAgendamentosSalaDesejo', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [AgendamentosNotebooksDesejados] (
    [Id] int NOT NULL IDENTITY,
    [FuncionarioName] nvarchar(max) NOT NULL,
    [NotebookPatrimonio] nvarchar(max) NOT NULL,
    [Data] date NOT NULL,
    [DataEntrega] date NULL,
    [Descricao] nvarchar(max) NOT NULL,
    [HorarioInicio] time NULL,
    [HorarioTermino] time NULL,
    [Ativo] bit NOT NULL,
    [DiaTodo] bit NOT NULL,
    [CriadoEm] datetime2 NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_AgendamentosNotebooksDesejados] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260506114702_CriarTabelaAgendamentosNotebooksDesejados', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AgendamentosNotebooksDesejados]') AND [c].[name] = N'DataEntrega');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [AgendamentosNotebooksDesejados] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [AgendamentosNotebooksDesejados] DROP COLUMN [DataEntrega];

DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AgendamentosNotebooksDesejados]') AND [c].[name] = N'HorarioTermino');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [AgendamentosNotebooksDesejados] DROP CONSTRAINT ' + @var1 + ';');
UPDATE [AgendamentosNotebooksDesejados] SET [HorarioTermino] = '00:00:00' WHERE [HorarioTermino] IS NULL;
ALTER TABLE [AgendamentosNotebooksDesejados] ALTER COLUMN [HorarioTermino] time NOT NULL;
ALTER TABLE [AgendamentosNotebooksDesejados] ADD DEFAULT '00:00:00' FOR [HorarioTermino];

DECLARE @var2 nvarchar(max);
SELECT @var2 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AgendamentosNotebooksDesejados]') AND [c].[name] = N'HorarioInicio');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [AgendamentosNotebooksDesejados] DROP CONSTRAINT ' + @var2 + ';');
UPDATE [AgendamentosNotebooksDesejados] SET [HorarioInicio] = '00:00:00' WHERE [HorarioInicio] IS NULL;
ALTER TABLE [AgendamentosNotebooksDesejados] ALTER COLUMN [HorarioInicio] time NOT NULL;
ALTER TABLE [AgendamentosNotebooksDesejados] ADD DEFAULT '00:00:00' FOR [HorarioInicio];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260507171312_AtualizarDadosDeAlgumasTabelas', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [FuncionarioFuncoes] (
    [Id] int NOT NULL IDENTITY,
    [FuncionarioId] int NOT NULL,
    [FuncaoId] int NOT NULL,
    [CriadoEm] datetime2 NOT NULL,
    [CriadoPorFuncionarioId] int NOT NULL,
    [Ativo] bit NOT NULL,
    CONSTRAINT [PK_FuncionarioFuncoes] PRIMARY KEY ([Id])
);

CREATE TABLE [Funcoes] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(100) NOT NULL,
    [Descricao] nvarchar(max) NULL,
    [Nivel] int NOT NULL,
    [Modulo] int NOT NULL,
    [Ativo] bit NOT NULL,
    CONSTRAINT [PK_Funcoes] PRIMARY KEY ([Id])
);

CREATE UNIQUE INDEX [IX_Funcoes_Nome] ON [Funcoes] ([Nome]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260519140216_CriarTabelaFuncoesEFuncionarioFuncoes', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var3 nvarchar(max);
SELECT @var3 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[FuncionarioFuncoes]') AND [c].[name] = N'CriadoPorFuncionarioId');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [FuncionarioFuncoes] DROP CONSTRAINT ' + @var3 + ';');
ALTER TABLE [FuncionarioFuncoes] DROP COLUMN [CriadoPorFuncionarioId];

DECLARE @var4 nvarchar(max);
SELECT @var4 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[FuncionarioFuncoes]') AND [c].[name] = N'FuncaoId');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [FuncionarioFuncoes] DROP CONSTRAINT ' + @var4 + ';');
ALTER TABLE [FuncionarioFuncoes] DROP COLUMN [FuncaoId];

DECLARE @var5 nvarchar(max);
SELECT @var5 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[FuncionarioFuncoes]') AND [c].[name] = N'FuncionarioId');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [FuncionarioFuncoes] DROP CONSTRAINT ' + @var5 + ';');
ALTER TABLE [FuncionarioFuncoes] DROP COLUMN [FuncionarioId];

ALTER TABLE [FuncionarioFuncoes] ADD [CriadoPorFuncionarioEmail] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [FuncionarioFuncoes] ADD [FuncaoNome] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [FuncionarioFuncoes] ADD [FuncionarioEmail] nvarchar(max) NOT NULL DEFAULT N'';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260521172335_AtualizarTipoColunasTabelaFuncaoFuncionario', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [FuncionarioFuncaoSalaPermissoes] (
    [Id] int NOT NULL IDENTITY,
    [FuncionarioFuncaoId] int NOT NULL,
    [Escopo] int NOT NULL,
    [PodeVisualizar] bit NOT NULL,
    [PodeAgendar] bit NOT NULL,
    [PodeCancelar] bit NOT NULL,
    [Ativo] bit NOT NULL,
    CONSTRAINT [PK_FuncionarioFuncaoSalaPermissoes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FuncionarioFuncaoSalaPermissoes_FuncionarioFuncoes_FuncionarioFuncaoId] FOREIGN KEY ([FuncionarioFuncaoId]) REFERENCES [FuncionarioFuncoes] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [FuncionarioFuncaoSalasPermitidas] (
    [Id] int NOT NULL IDENTITY,
    [FuncionarioFuncaoSalaPermissaoId] int NOT NULL,
    [SalaId] int NOT NULL,
    [Ativo] bit NOT NULL,
    CONSTRAINT [PK_FuncionarioFuncaoSalasPermitidas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FuncionarioFuncaoSalasPermitidas_FuncionarioFuncaoSalaPermissoes_FuncionarioFuncaoSalaPermissaoId] FOREIGN KEY ([FuncionarioFuncaoSalaPermissaoId]) REFERENCES [FuncionarioFuncaoSalaPermissoes] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_FuncionarioFuncaoSalasPermitidas_Salas_SalaId] FOREIGN KEY ([SalaId]) REFERENCES [Salas] ([Id]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX [IX_FuncionarioFuncaoSalaPermissoes_FuncionarioFuncaoId] ON [FuncionarioFuncaoSalaPermissoes] ([FuncionarioFuncaoId]);

CREATE UNIQUE INDEX [IX_FuncionarioFuncaoSalasPermitidas_FuncionarioFuncaoSalaPermissaoId_SalaId] ON [FuncionarioFuncaoSalasPermitidas] ([FuncionarioFuncaoSalaPermissaoId], [SalaId]);

CREATE INDEX [IX_FuncionarioFuncaoSalasPermitidas_SalaId] ON [FuncionarioFuncaoSalasPermitidas] ([SalaId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260526164531_CriarTabelaPermissaoSalaESalasPermitidas', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [FuncionarioFuncaoSalaPermissoes] DROP CONSTRAINT [FK_FuncionarioFuncaoSalaPermissoes_FuncionarioFuncoes_FuncionarioFuncaoId];

EXEC sp_rename N'[FuncionarioFuncaoSalaPermissoes].[FuncionarioFuncaoId]', N'FuncaoId', 'COLUMN';

EXEC sp_rename N'[FuncionarioFuncaoSalaPermissoes].[IX_FuncionarioFuncaoSalaPermissoes_FuncionarioFuncaoId]', N'IX_FuncionarioFuncaoSalaPermissoes_FuncaoId', 'INDEX';

ALTER TABLE [FuncionarioFuncaoSalaPermissoes] ADD CONSTRAINT [FK_FuncionarioFuncaoSalaPermissoes_FuncionarioFuncoes_FuncaoId] FOREIGN KEY ([FuncaoId]) REFERENCES [FuncionarioFuncoes] ([Id]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260527105416_atualizarTabelaFuncaoSalaPermissao', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [FuncionarioFuncaoSalaPermissoes] DROP CONSTRAINT [FK_FuncionarioFuncaoSalaPermissoes_FuncionarioFuncoes_FuncaoId];

ALTER TABLE [FuncionarioFuncaoSalaPermissoes] ADD CONSTRAINT [FK_FuncionarioFuncaoSalaPermissoes_Funcoes_FuncaoId] FOREIGN KEY ([FuncaoId]) REFERENCES [Funcoes] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260527112840_FixMigrationAtualizarColuna', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
DROP TABLE [Requisicoes];

DROP TABLE [Upvote];

DECLARE @var6 nvarchar(max);
SELECT @var6 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Funcionarios]') AND [c].[name] = N'Funcao');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Funcionarios] DROP CONSTRAINT ' + @var6 + ';');
ALTER TABLE [Funcionarios] DROP COLUMN [Funcao];

DECLARE @var7 nvarchar(max);
SELECT @var7 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Funcionarios]') AND [c].[name] = N'Token');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [Funcionarios] DROP CONSTRAINT ' + @var7 + ';');
ALTER TABLE [Funcionarios] DROP COLUMN [Token];

DECLARE @var8 nvarchar(max);
SELECT @var8 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Funcionarios]') AND [c].[name] = N'TokenExpiration');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [Funcionarios] DROP CONSTRAINT ' + @var8 + ';');
ALTER TABLE [Funcionarios] DROP COLUMN [TokenExpiration];

EXEC sp_rename N'[Funcionarios].[Password]', N'PasswordHash', 'COLUMN';

EXEC sp_rename N'[Funcionarios].[ADM]', N'IsAdmin', 'COLUMN';

CREATE TABLE [Tokens] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Token] nvarchar(max) NOT NULL,
    [CreatedAt] date NOT NULL,
    [TokenExpiration] datetime2 NOT NULL,
    [IsExpired] bit NOT NULL,
    CONSTRAINT [PK_Tokens] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260626150254_CreateTokensTable', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Tokens] ADD [Purpose] int NOT NULL DEFAULT 0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260626162000_AddPurposeToTokens', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [DispositivosDiversos] (
    [Id] int NOT NULL IDENTITY,
    [Patrimonio] nvarchar(max) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_DispositivosDiversos] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260702110238_AddDispositivosDiversosTable', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
EXEC sp_rename N'[DispositivosDiversos].[UpdatedAt]', N'DataAlteracao', 'COLUMN';

EXEC sp_rename N'[DispositivosDiversos].[Type]', N'Tipo', 'COLUMN';

EXEC sp_rename N'[DispositivosDiversos].[Name]', N'Nome', 'COLUMN';

EXEC sp_rename N'[DispositivosDiversos].[IsActive]', N'Ativo', 'COLUMN';

EXEC sp_rename N'[DispositivosDiversos].[Description]', N'Descricao', 'COLUMN';

EXEC sp_rename N'[DispositivosDiversos].[CreatedAt]', N'DataCriacao', 'COLUMN';

CREATE TABLE [AgendamentosDispositivosDiversos] (
    [Id] int NOT NULL IDENTITY,
    [EmailFuncionario] nvarchar(max) NOT NULL,
    [Patrimonio] nvarchar(max) NOT NULL,
    [Nome] nvarchar(max) NOT NULL,
    [Data] date NOT NULL,
    [HorarioInicio] time NOT NULL,
    [HorarioFim] time NOT NULL,
    [Descricao] nvarchar(max) NOT NULL,
    [Ativo] bit NOT NULL,
    CONSTRAINT [PK_AgendamentosDispositivosDiversos] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260702131451_AddAgendamentosDispositivosDiversos', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [FuncionarioDados] (
    [Id] int NOT NULL IDENTITY,
    [FuncionarioId] int NOT NULL,
    [PhoneNumber] nvarchar(max) NULL,
    CONSTRAINT [PK_FuncionarioDados] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260827213030_refactotdatabase', N'10.0.10');

COMMIT;
GO


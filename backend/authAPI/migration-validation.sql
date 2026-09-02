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
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [Agendamentos] (
        [Id] int NOT NULL IDENTITY,
        [SalaName] nvarchar(max) NOT NULL,
        [FuncionarioName] nvarchar(max) NOT NULL,
        [Data] date NOT NULL,
        [Descricao] nvarchar(max) NOT NULL,
        [HorarioInicio] time NOT NULL,
        [HorarioTermino] time NOT NULL,
        [Som] bit NOT NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_Agendamentos] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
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
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [AgendamentosNotebooksDesejados] (
        [Id] int NOT NULL IDENTITY,
        [FuncionarioName] nvarchar(max) NOT NULL,
        [NotebookPatrimonio] nvarchar(max) NOT NULL,
        [Data] date NOT NULL,
        [Descricao] nvarchar(max) NOT NULL,
        [HorarioInicio] time NOT NULL,
        [HorarioTermino] time NOT NULL,
        [Ativo] bit NOT NULL,
        [DiaTodo] bit NOT NULL,
        [CriadoEm] datetime2 NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_AgendamentosNotebooksDesejados] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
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
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [Alertas] (
        [Id] int NOT NULL IDENTITY,
        [Titulo] nvarchar(max) NOT NULL,
        [Mensagem] nvarchar(max) NOT NULL,
        [CriadoPor] nvarchar(max) NOT NULL,
        [CriadoEm] datetime2 NOT NULL,
        CONSTRAINT [PK_Alertas] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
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
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [DispositivosDiversos] (
        [Id] int NOT NULL IDENTITY,
        [Patrimonio] nvarchar(max) NOT NULL,
        [Nome] nvarchar(max) NOT NULL,
        [Tipo] nvarchar(max) NOT NULL,
        [Descricao] nvarchar(max) NOT NULL,
        [Ativo] bit NOT NULL,
        [DataAlteracao] datetime2 NOT NULL,
        [DataCriacao] datetime2 NOT NULL,
        CONSTRAINT [PK_DispositivosDiversos] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [FuncionarioDados] (
        [Id] int NOT NULL IDENTITY,
        [FuncionarioId] int NOT NULL,
        [PhoneNumber] nvarchar(max) NULL,
        CONSTRAINT [PK_FuncionarioDados] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [FuncionarioFuncoes] (
        [Id] int NOT NULL IDENTITY,
        [FuncionarioEmail] nvarchar(max) NOT NULL,
        [FuncaoNome] nvarchar(max) NOT NULL,
        [CriadoEm] datetime2 NOT NULL,
        [CriadoPorFuncionarioEmail] nvarchar(max) NOT NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_FuncionarioFuncoes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [Funcionarios] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [IsAdmin] bit NOT NULL,
        [LastVerify] datetime2 NULL,
        [EmailVerified] bit NOT NULL,
        [Ativo] bit NOT NULL,
        [DataCriacao] datetime2 NOT NULL,
        [DataAlteracao] datetime2 NOT NULL,
        CONSTRAINT [PK_Funcionarios] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [Funcoes] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(100) NOT NULL,
        [Descricao] nvarchar(max) NULL,
        [Nivel] int NOT NULL,
        [Modulo] int NOT NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_Funcoes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [Notebooks] (
        [Id] int NOT NULL IDENTITY,
        [Patrimonio] nvarchar(max) NULL,
        [Model] nvarchar(max) NULL,
        [Disponivel] bit NOT NULL,
        [Observacao] nvarchar(max) NULL,
        CONSTRAINT [PK_Notebooks] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [NotebooksAgendamentos] (
        [Id] int NOT NULL IDENTITY,
        [NotebookPatrimonio] nvarchar(max) NOT NULL,
        [FuncionarioName] nvarchar(max) NOT NULL,
        [Data] date NOT NULL,
        [DataEntrega] date NULL,
        [Descricao] nvarchar(max) NOT NULL,
        [HorarioInicio] time NULL,
        [HorarioTermino] time NULL,
        [Ativo] bit NOT NULL,
        [DiaTodo] bit NOT NULL,
        CONSTRAINT [PK_NotebooksAgendamentos] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [Salas] (
        [Id] int NOT NULL IDENTITY,
        [SalaName] nvarchar(max) NOT NULL,
        [SalaDescription] nvarchar(max) NOT NULL,
        [DataCriacao] datetime2 NOT NULL,
        [DataAlteracao] datetime2 NOT NULL,
        CONSTRAINT [PK_Salas] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [Tokens] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Token] nvarchar(max) NOT NULL,
        [Purpose] int NOT NULL,
        [CreatedAt] date NOT NULL,
        [TokenExpiration] datetime2 NOT NULL,
        [IsExpired] bit NOT NULL,
        CONSTRAINT [PK_Tokens] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [RefreshTokens] (
        [Id] int NOT NULL IDENTITY,
        [FuncionarioId] int NOT NULL,
        [TokenHash] nvarchar(450) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [ExpiresAt] datetime2 NOT NULL,
        [Revoked] bit NOT NULL,
        [RevokedAt] datetime2 NULL,
        [Used] bit NOT NULL,
        [UsedAt] datetime2 NULL,
        [ReplacedByTokenId] int NULL,
        [ReasonRevoked] nvarchar(max) NULL,
        CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RefreshTokens_Funcionarios_FuncionarioId] FOREIGN KEY ([FuncionarioId]) REFERENCES [Funcionarios] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RefreshTokens_RefreshTokens_ReplacedByTokenId] FOREIGN KEY ([ReplacedByTokenId]) REFERENCES [RefreshTokens] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [FuncionarioFuncaoSalaPermissoes] (
        [Id] int NOT NULL IDENTITY,
        [FuncaoId] int NOT NULL,
        [Escopo] int NOT NULL,
        [PodeVisualizar] bit NOT NULL,
        [PodeAgendar] bit NOT NULL,
        [PodeCancelar] bit NOT NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_FuncionarioFuncaoSalaPermissoes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FuncionarioFuncaoSalaPermissoes_Funcoes_FuncaoId] FOREIGN KEY ([FuncaoId]) REFERENCES [Funcoes] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE TABLE [FuncionarioFuncaoSalasPermitidas] (
        [Id] int NOT NULL IDENTITY,
        [FuncionarioFuncaoSalaPermissaoId] int NOT NULL,
        [SalaId] int NOT NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_FuncionarioFuncaoSalasPermitidas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FuncionarioFuncaoSalasPermitidas_FuncionarioFuncaoSalaPermissoes_FuncionarioFuncaoSalaPermissaoId] FOREIGN KEY ([FuncionarioFuncaoSalaPermissaoId]) REFERENCES [FuncionarioFuncaoSalaPermissoes] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_FuncionarioFuncaoSalasPermitidas_Salas_SalaId] FOREIGN KEY ([SalaId]) REFERENCES [Salas] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE UNIQUE INDEX [IX_FuncionarioFuncaoSalaPermissoes_FuncaoId] ON [FuncionarioFuncaoSalaPermissoes] ([FuncaoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE UNIQUE INDEX [IX_FuncionarioFuncaoSalasPermitidas_FuncionarioFuncaoSalaPermissaoId_SalaId] ON [FuncionarioFuncaoSalasPermitidas] ([FuncionarioFuncaoSalaPermissaoId], [SalaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE INDEX [IX_FuncionarioFuncaoSalasPermitidas_SalaId] ON [FuncionarioFuncaoSalasPermitidas] ([SalaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Funcoes_Nome] ON [Funcoes] ([Nome]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_FuncionarioId] ON [RefreshTokens] ([FuncionarioId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_ReplacedByTokenId] ON [RefreshTokens] ([ReplacedByTokenId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [RefreshTokens] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829140240_InitialMigration'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260829140240_InitialMigration', N'10.0.10');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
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
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Tokens]') AND [c].[name] = N'Token');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [Tokens] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [Tokens] ALTER COLUMN [Token] nvarchar(64) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Salas]') AND [c].[name] = N'SalaName');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Salas] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [Salas] ALTER COLUMN [SalaName] nvarchar(100) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DROP INDEX [IX_RefreshTokens_TokenHash] ON [RefreshTokens];
    DECLARE @var2 nvarchar(max);
    SELECT @var2 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RefreshTokens]') AND [c].[name] = N'TokenHash');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [RefreshTokens] DROP CONSTRAINT ' + @var2 + ';');
    ALTER TABLE [RefreshTokens] ALTER COLUMN [TokenHash] nvarchar(64) NOT NULL;
    CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [RefreshTokens] ([TokenHash]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DECLARE @var3 nvarchar(max);
    SELECT @var3 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[NotebooksAgendamentos]') AND [c].[name] = N'NotebookPatrimonio');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [NotebooksAgendamentos] DROP CONSTRAINT ' + @var3 + ';');
    ALTER TABLE [NotebooksAgendamentos] ALTER COLUMN [NotebookPatrimonio] nvarchar(100) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DECLARE @var4 nvarchar(max);
    SELECT @var4 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[NotebooksAgendamentos]') AND [c].[name] = N'FuncionarioName');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [NotebooksAgendamentos] DROP CONSTRAINT ' + @var4 + ';');
    ALTER TABLE [NotebooksAgendamentos] ALTER COLUMN [FuncionarioName] nvarchar(320) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DECLARE @var5 nvarchar(max);
    SELECT @var5 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Notebooks]') AND [c].[name] = N'Patrimonio');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Notebooks] DROP CONSTRAINT ' + @var5 + ';');
    ALTER TABLE [Notebooks] ALTER COLUMN [Patrimonio] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DECLARE @var6 nvarchar(max);
    SELECT @var6 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Funcionarios]') AND [c].[name] = N'Name');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Funcionarios] DROP CONSTRAINT ' + @var6 + ';');
    ALTER TABLE [Funcionarios] ALTER COLUMN [Name] nvarchar(320) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DECLARE @var7 nvarchar(max);
    SELECT @var7 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[DispositivosDiversos]') AND [c].[name] = N'Patrimonio');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [DispositivosDiversos] DROP CONSTRAINT ' + @var7 + ';');
    ALTER TABLE [DispositivosDiversos] ALTER COLUMN [Patrimonio] nvarchar(100) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DECLARE @var8 nvarchar(max);
    SELECT @var8 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[DiasBloqueados]') AND [c].[name] = N'NomeSala');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [DiasBloqueados] DROP CONSTRAINT ' + @var8 + ';');
    ALTER TABLE [DiasBloqueados] ALTER COLUMN [NomeSala] nvarchar(450) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DECLARE @var9 nvarchar(max);
    SELECT @var9 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AgendamentosDispositivosDiversos]') AND [c].[name] = N'Patrimonio');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [AgendamentosDispositivosDiversos] DROP CONSTRAINT ' + @var9 + ';');
    ALTER TABLE [AgendamentosDispositivosDiversos] ALTER COLUMN [Patrimonio] nvarchar(100) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DECLARE @var10 nvarchar(max);
    SELECT @var10 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AgendamentosDispositivosDiversos]') AND [c].[name] = N'EmailFuncionario');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [AgendamentosDispositivosDiversos] DROP CONSTRAINT ' + @var10 + ';');
    ALTER TABLE [AgendamentosDispositivosDiversos] ALTER COLUMN [EmailFuncionario] nvarchar(320) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DECLARE @var11 nvarchar(max);
    SELECT @var11 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Agendamentos]') AND [c].[name] = N'SalaName');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [Agendamentos] DROP CONSTRAINT ' + @var11 + ';');
    ALTER TABLE [Agendamentos] ALTER COLUMN [SalaName] nvarchar(100) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    DECLARE @var12 nvarchar(max);
    SELECT @var12 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Agendamentos]') AND [c].[name] = N'FuncionarioName');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [Agendamentos] DROP CONSTRAINT ' + @var12 + ';');
    ALTER TABLE [Agendamentos] ALTER COLUMN [FuncionarioName] nvarchar(320) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    CREATE INDEX [IX_Tokens_UserId_Purpose_IsExpired_Id] ON [Tokens] ([UserId], [Purpose], [IsExpired], [Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Salas_SalaName] ON [Salas] ([SalaName]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    CREATE INDEX [IX_NotebooksAgendamentos_FuncionarioName_Ativo_Data] ON [NotebooksAgendamentos] ([FuncionarioName], [Ativo], [Data]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    CREATE INDEX [IX_NotebooksAgendamentos_NotebookPatrimonio_Ativo_Data_DataEntrega] ON [NotebooksAgendamentos] ([NotebookPatrimonio], [Ativo], [Data], [DataEntrega]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Notebooks_Patrimonio] ON [Notebooks] ([Patrimonio]) WHERE [Patrimonio] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Funcionarios_Name] ON [Funcionarios] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DispositivosDiversos_Patrimonio] ON [DispositivosDiversos] ([Patrimonio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    CREATE INDEX [IX_DiasBloqueados_NomeSala_Ativo_Data_DataFim] ON [DiasBloqueados] ([NomeSala], [Ativo], [Data], [DataFim]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    CREATE INDEX [IX_AgendamentosDispositivosDiversos_EmailFuncionario_Ativo_Data] ON [AgendamentosDispositivosDiversos] ([EmailFuncionario], [Ativo], [Data]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    CREATE INDEX [IX_AgendamentosDispositivosDiversos_Patrimonio_Data_Ativo_HorarioInicio_HorarioFim] ON [AgendamentosDispositivosDiversos] ([Patrimonio], [Data], [Ativo], [HorarioInicio], [HorarioFim]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    CREATE INDEX [IX_Agendamentos_FuncionarioName_Ativo_Data] ON [Agendamentos] ([FuncionarioName], [Ativo], [Data]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    CREATE INDEX [IX_Agendamentos_SalaName_Data_Ativo_HorarioInicio_HorarioTermino] ON [Agendamentos] ([SalaName], [Data], [Ativo], [HorarioInicio], [HorarioTermino]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260829192657_TechnicalHardening'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260829192657_TechnicalHardening', N'10.0.10');
END;

COMMIT;
GO


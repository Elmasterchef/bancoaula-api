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
CREATE TABLE [Agencias] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(100) NOT NULL,
    [Cidade] nvarchar(60) NOT NULL,
    CONSTRAINT [PK_Agencias] PRIMARY KEY ([Id])
);

CREATE TABLE [Clientes] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(100) NOT NULL,
    [Cpf] nchar(11) NOT NULL,
    [Email] nvarchar(100) NULL,
    [Cidade] nvarchar(60) NULL,
    CONSTRAINT [PK_Clientes] PRIMARY KEY ([Id])
);

CREATE TABLE [Contas] (
    [Id] int NOT NULL IDENTITY,
    [ClienteId] int NOT NULL,
    [AgenciaId] int NOT NULL,
    [Numero] nvarchar(20) NOT NULL,
    [Tipo] nvarchar(30) NOT NULL,
    [Saldo] decimal(12,2) NOT NULL,
    [Ativa] bit NOT NULL,
    CONSTRAINT [PK_Contas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Contas_Agencias_AgenciaId] FOREIGN KEY ([AgenciaId]) REFERENCES [Agencias] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Contas_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Transacoes] (
    [Id] int NOT NULL IDENTITY,
    [ContaId] int NOT NULL,
    [Descricao] nvarchar(200) NOT NULL,
    [Tipo] nvarchar(30) NOT NULL,
    [Valor] decimal(12,2) NOT NULL,
    [DataHora] datetime2 NOT NULL,
    CONSTRAINT [PK_Transacoes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Transacoes_Contas_ContaId] FOREIGN KEY ([ContaId]) REFERENCES [Contas] ([Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_Clientes_Cpf] ON [Clientes] ([Cpf]);

CREATE INDEX [IX_Contas_AgenciaId] ON [Contas] ([AgenciaId]);

CREATE INDEX [IX_Contas_ClienteId] ON [Contas] ([ClienteId]);

CREATE UNIQUE INDEX [IX_Contas_Numero] ON [Contas] ([Numero]);

CREATE INDEX [IX_Transacoes_ContaId] ON [Transacoes] ([ContaId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130102349_Inicial', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cidade', N'Nome') AND [object_id] = OBJECT_ID(N'[Agencias]'))
    SET IDENTITY_INSERT [Agencias] ON;
INSERT INTO [Agencias] ([Id], [Cidade], [Nome])
VALUES (1, N'Florianópolis', N'Agência Centro'),
(2, N'Florianópolis', N'Agência Trindade'),
(3, N'Joinville', N'Agência América');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cidade', N'Nome') AND [object_id] = OBJECT_ID(N'[Agencias]'))
    SET IDENTITY_INSERT [Agencias] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cidade', N'Cpf', N'Email', N'Nome') AND [object_id] = OBJECT_ID(N'[Clientes]'))
    SET IDENTITY_INSERT [Clientes] ON;
INSERT INTO [Clientes] ([Id], [Cidade], [Cpf], [Email], [Nome])
VALUES (1, N'Florianópolis', N'12345678901', N'ana.souza@email.com', N'Ana Paula Souza'),
(2, N'São José', N'23456789012', N'bruno.lima@email.com', N'Bruno Henrique Lima'),
(3, N'Florianópolis', N'34567890123', N'carla.mendes@email.com', N'Carla Mendes'),
(4, N'Joinville', N'45678901234', N'diego.rocha@email.com', N'Diego Rocha'),
(5, N'Joinville', N'56789012345', N'eduarda.alves@email.com', N'Eduarda Alves');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cidade', N'Cpf', N'Email', N'Nome') AND [object_id] = OBJECT_ID(N'[Clientes]'))
    SET IDENTITY_INSERT [Clientes] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AgenciaId', N'Ativa', N'ClienteId', N'Numero', N'Saldo', N'Tipo') AND [object_id] = OBJECT_ID(N'[Contas]'))
    SET IDENTITY_INSERT [Contas] ON;
INSERT INTO [Contas] ([Id], [AgenciaId], [Ativa], [ClienteId], [Numero], [Saldo], [Tipo])
VALUES (1, 1, CAST(1 AS bit), 1, N'10001-1', 2500.0, N'Corrente'),
(2, 1, CAST(1 AS bit), 1, N'10001-2', 8000.0, N'Poupanca'),
(3, 2, CAST(1 AS bit), 2, N'20001-1', 1200.0, N'Corrente'),
(4, 2, CAST(1 AS bit), 3, N'20002-1', 3200.0, N'Salario'),
(5, 3, CAST(1 AS bit), 4, N'30001-1', 450.0, N'Corrente'),
(6, 3, CAST(1 AS bit), 5, N'30002-1', 0.0, N'Corrente');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AgenciaId', N'Ativa', N'ClienteId', N'Numero', N'Saldo', N'Tipo') AND [object_id] = OBJECT_ID(N'[Contas]'))
    SET IDENTITY_INSERT [Contas] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ContaId', N'DataHora', N'Descricao', N'Tipo', N'Valor') AND [object_id] = OBJECT_ID(N'[Transacoes]'))
    SET IDENTITY_INSERT [Transacoes] ON;
INSERT INTO [Transacoes] ([Id], [ContaId], [DataHora], [Descricao], [Tipo], [Valor])
VALUES (1, 1, '2026-11-02T09:00:00.0000000', N'Depósito inicial', N'Deposito', 3000.0),
(2, 1, '2026-11-05T14:20:00.0000000', N'Saque no caixa eletrônico', N'Saque', 500.0),
(3, 2, '2026-11-02T09:15:00.0000000', N'Depósito inicial', N'Deposito', 8000.0),
(4, 3, '2026-11-03T10:00:00.0000000', N'Depósito inicial', N'Deposito', 1215.0),
(5, 3, '2026-11-10T08:00:00.0000000', N'Tarifa de manutenção', N'Tarifa', 15.0),
(6, 4, '2026-11-05T07:00:00.0000000', N'Crédito de salário', N'Deposito', 3200.0),
(7, 5, '2026-11-06T16:45:00.0000000', N'Depósito inicial', N'Deposito', 450.0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ContaId', N'DataHora', N'Descricao', N'Tipo', N'Valor') AND [object_id] = OBJECT_ID(N'[Transacoes]'))
    SET IDENTITY_INSERT [Transacoes] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130102437_SeedInicial', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Contas] ADD [RowVersion] rowversion NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130103422_ConcorrenciaConta', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Emprestimos] (
    [Id] int NOT NULL IDENTITY,
    [ClienteId] int NOT NULL,
    [ContaId] int NOT NULL,
    [ValorSolicitado] decimal(12,2) NOT NULL,
    [TaxaJurosMensal] decimal(5,4) NOT NULL,
    [QuantidadeParcelas] int NOT NULL,
    [Status] nvarchar(30) NOT NULL,
    [MotivoRecusa] nvarchar(300) NULL,
    [DataSolicitacao] datetime2 NOT NULL,
    CONSTRAINT [PK_Emprestimos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Emprestimos_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Emprestimos_Contas_ContaId] FOREIGN KEY ([ContaId]) REFERENCES [Contas] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Parcelas] (
    [Id] int NOT NULL IDENTITY,
    [EmprestimoId] int NOT NULL,
    [Numero] int NOT NULL,
    [Valor] decimal(12,2) NOT NULL,
    [DataVencimento] datetime2 NOT NULL,
    [Status] nvarchar(30) NOT NULL,
    [DataPagamento] datetime2 NULL,
    CONSTRAINT [PK_Parcelas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Parcelas_Emprestimos_EmprestimoId] FOREIGN KEY ([EmprestimoId]) REFERENCES [Emprestimos] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Emprestimos_ClienteId] ON [Emprestimos] ([ClienteId]);

CREATE INDEX [IX_Emprestimos_ContaId] ON [Emprestimos] ([ContaId]);

CREATE UNIQUE INDEX [IX_Parcelas_EmprestimoId_Numero] ON [Parcelas] ([EmprestimoId], [Numero]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130103728_EmprestimosEParcelas', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Cartoes] (
    [Id] int NOT NULL IDENTITY,
    [ContaId] int NOT NULL,
    [Numero] nchar(16) NOT NULL,
    [NomeImpresso] nvarchar(60) NOT NULL,
    [Limite] decimal(12,2) NOT NULL,
    [LimiteDisponivel] decimal(12,2) NOT NULL,
    [Status] nvarchar(30) NOT NULL,
    [DataEmissao] datetime2 NOT NULL,
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK_Cartoes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Cartoes_Contas_ContaId] FOREIGN KEY ([ContaId]) REFERENCES [Contas] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ComprasCartao] (
    [Id] int NOT NULL IDENTITY,
    [CartaoId] int NOT NULL,
    [Descricao] nvarchar(200) NOT NULL,
    [Valor] decimal(12,2) NOT NULL,
    [DataCompra] datetime2 NOT NULL,
    [Paga] bit NOT NULL,
    CONSTRAINT [PK_ComprasCartao] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ComprasCartao_Cartoes_CartaoId] FOREIGN KEY ([CartaoId]) REFERENCES [Cartoes] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Cartoes_ContaId] ON [Cartoes] ([ContaId]);

CREATE UNIQUE INDEX [IX_Cartoes_Numero] ON [Cartoes] ([Numero]);

CREATE INDEX [IX_ComprasCartao_CartaoId] ON [ComprasCartao] ([CartaoId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130104304_CartoesECompras', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
UPDATE [Agencias] SET [Cidade] = N'Campo Grande', [Nome] = N'Centro'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Agencias] SET [Cidade] = N'Campo Grande', [Nome] = N'Moreninhas'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Clientes] SET [Cidade] = N'Campo Grande', [Cpf] = N'11111111111', [Email] = NULL, [Nome] = N'João da Silva'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Clientes] SET [Cidade] = N'Campo Grande', [Cpf] = N'22222222222', [Email] = NULL, [Nome] = N'Maria Oliveira'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Clientes] SET [Cidade] = N'Campo Grande'
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Clientes] SET [Cidade] = N'Campo Grande'
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Clientes] SET [Cidade] = N'Campo Grande'
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Contas] SET [AgenciaId] = 1
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Contas] SET [AgenciaId] = 2
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


DELETE FROM [Agencias]
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261201093905_AjustaSeedDadosDaAula', N'10.0.15');

COMMIT;
GO


IF OBJECT_ID('dbo.Contratacoes', 'U') IS NOT NULL DROP TABLE dbo.Contratacoes;
IF OBJECT_ID('dbo.Produtos', 'U') IS NOT NULL DROP TABLE dbo.Produtos;
IF OBJECT_ID('dbo.Clientes', 'U') IS NOT NULL DROP TABLE dbo.Clientes;

CREATE TABLE dbo.Clientes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(120) NOT NULL,
    Cpf NVARCHAR(14) NOT NULL UNIQUE,
    Email NVARCHAR(120) NOT NULL,
    Telefone NVARCHAR(20) NULL,
    CriadoEm DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.Produtos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(120) NOT NULL,
    Tipo NVARCHAR(50) NOT NULL,
    TaxaJuros DECIMAL(10,2) NULL,
    Ativo BIT NOT NULL DEFAULT 1,
    CriadoEm DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.Contratacoes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ClienteId INT NOT NULL,
    ProdutoId INT NOT NULL,
    Valor DECIMAL(18,2) NOT NULL,
    QuantidadeParcelas INT NOT NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'PENDENTE',
    DataContratacao DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_Contratacoes_Clientes
        FOREIGN KEY (ClienteId) REFERENCES dbo.Clientes(Id),

    CONSTRAINT FK_Contratacoes_Produtos
        FOREIGN KEY (ProdutoId) REFERENCES dbo.Produtos(Id)
);

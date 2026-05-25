# DimDim API - Checkpoint Pipelines CI/CD

Projeto simples em **.NET 8 Web API** para usar no checkpoint de DevOps / Azure Pipelines.

## Objetivo

A API simula um sistema da DimDim para cadastro de clientes, produtos financeiros e contratações.

## Tecnologias

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server / Azure SQL
- Swagger
- xUnit para testes
- Azure DevOps Pipelines

## Tabelas

O projeto possui 3 tabelas:

- `Clientes`
- `Produtos`
- `Contratacoes`

Relacionamentos:

- Um cliente pode ter várias contratações.
- Um produto pode estar em várias contratações.
- Cada contratação pertence a um cliente e a um produto.

## Como executar localmente

1. Configure a connection string no arquivo `appsettings.Development.json`.

2. Restaure os pacotes:

```bash
dotnet restore
```

3. Execute os testes:

```bash
dotnet test
```

4. Execute a API:

```bash
dotnet run --project src/DimDim.Api/DimDim.Api.csproj
```

5. Acesse o Swagger:

```txt
https://localhost:7001/swagger
```

ou

```txt
http://localhost:5000/swagger
```

## Endpoints principais

### Clientes

- `GET /api/clientes`
- `GET /api/clientes/{id}`
- `POST /api/clientes`
- `PUT /api/clientes/{id}`
- `DELETE /api/clientes/{id}`

### Produtos

- `GET /api/produtos`
- `GET /api/produtos/{id}`
- `POST /api/produtos`
- `PUT /api/produtos/{id}`
- `DELETE /api/produtos/{id}`

### Contratações

- `GET /api/contratacoes`
- `GET /api/contratacoes/{id}`
- `POST /api/contratacoes`
- `PUT /api/contratacoes/{id}`
- `DELETE /api/contratacoes/{id}`

## Observação para o checkpoint

Este projeto foi preparado para atender aos requisitos:

- API completa com CRUD.
- Mais de duas tabelas.
- Tabelas com relacionamento.
- Script SQL incluído.
- JSONs de exemplo para testes dos endpoints.
- Pipeline YAML com build, testes e publicação de artefato.

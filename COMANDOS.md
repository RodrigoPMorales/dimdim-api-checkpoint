# Comandos principais

## Restaurar

```bash
dotnet restore
```

## Compilar

```bash
dotnet build
```

## Testar

```bash
dotnet test
```

## Rodar API

```bash
dotnet run --project src/DimDim.Api/DimDim.Api.csproj
```

## Criar commit inicial

```bash
git init
git add .
git commit -m "chore: projeto inicial dimdim api"
git branch -M main
git remote add origin URL_DO_AZURE_REPOS
git push -u origin main
```

## Branch da task

```bash
git checkout -b feature/560209-pipeline
git add .
git commit -m "docs: evidencia fluxo ci cd #NUMERO_DA_TASK"
git push -u origin feature/560209-pipeline
```

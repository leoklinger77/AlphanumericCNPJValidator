# AlphanumericCNPJValidator

Validador de **CNPJ** que aceita tanto o formato **numérico** quanto o formato **alfanumérico** (12 primeiros caracteres alfanuméricos + 2 dígitos verificadores numéricos).

O projeto é um console app em .NET: ao executar **sem argumentos**, ele roda uma **demonstração** com exemplos e mostra como usar.

## Requisitos

- .NET SDK 8.0+

## Executar (demonstração)

Na raiz do repositório:

```bash
dotnet run --project src/AlphanumericCNPJ/AlphanumericCNPJ.csproj
```

## Executar (validando seus CNPJs)

```bash
dotnet run --project src/AlphanumericCNPJ/AlphanumericCNPJ.csproj -- <cnpj> [<cnpj> ...]
```

### Exemplos

CNPJ numérico (com e sem máscara):

```bash
dotnet run --project src/AlphanumericCNPJ/AlphanumericCNPJ.csproj -- 04252011000110 "04.252.011/0001-10"
```

CNPJ alfanumérico:

```bash
dotnet run --project src/AlphanumericCNPJ/AlphanumericCNPJ.csproj -- A1B2C3D4E5F668 A1B2C3D4E5F667
```

Ajuda:

```bash
dotnet run --project src/AlphanumericCNPJ/AlphanumericCNPJ.csproj -- --help
```

## Como usar no código

A validação está em `DocumentValidations.IsValidCnpj`.

```csharp
var ok1 = DocumentValidations.IsValidCnpj("04.252.011/0001-10");
var ok2 = DocumentValidations.IsValidCnpj("A1B2C3D4E5F668");
```

## Notas da implementação

- Pontuação é ignorada (`.`, `/`, `-`).
- Os 2 últimos caracteres (DV) precisam ser numéricos.
- Para o cálculo, cada caractere é convertido para valor numérico via `(int)c - 48`:
  - `'0'..'9'`  `0..9`
  - `'A'..'Z'`  `17..42`

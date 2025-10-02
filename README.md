# Mottu Patio API

Integrantes Do grupo

João henrique Dias | RM556221
Felipe Horta Gresele   |  RM556955
Arthur Cardoso Carinhanha   |  RM550615

API RESTful para gerenciamento de pátio de motos, desenvolvida em .NET 8 com Oracle Database.

## Tecnologias Utilizadas

- .NET 8.0
- ASP.NET Core Web API
- Entity Framework Core
- Oracle Database
- Swagger/OpenAPI

## Estrutura do Projeto

```
Mottu.PatioAPI/
??? Controllers/          # Endpoints da API
??? Data/                # DbContext e configurações do banco
??? Models/              # Entidades do domínio
??? Interfaces/          # Contratos de serviços e repositórios
??? Repositories/        # Implementação do padrão Repository
??? Services/            # Lógica de negócio
??? Program.cs           # Configuração da aplicação
??? appsettings.json     # Configurações e connection string
```

## Pré-requisitos

- .NET SDK 8.0 ou superior
- Oracle Database (ou acesso ao Oracle da FIAP)
- SQL Developer ou SQL*Plus (para executar scripts SQL)
- Postman ou navegador (para testar a API)

## Configuração do Banco de Dados

### 1. Executar o Script SQL

Conecte-se ao Oracle e execute o script completo:

```bash
# Credenciais da FIAP
User: rm556221
Password: 120705
Server: oracle.fiap.com.br:1521/ORCL
```

Execute o arquivo `script_banco_completo.sql` que contém:
- Criação das tabelas (MOTO, PESSOA, MOVIMENTACAO)
- Sequences para IDs automáticos
- Triggers de auto-incremento
- Dados de exemplo

### 2. Connection String

A connection string já está configurada no `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "OracleConnection": "User Id=rm556221;Password=120705;Data Source=oracle.fiap.com.br:1521/ORCL"
  }
}
```

## Como Executar o Projeto

### 1. Clonar/Baixar o projeto

### 2. Restaurar dependências
```bash
dotnet restore
```

### 3. Compilar
```bash
dotnet build
```

### 4. Executar
```bash
dotnet run
```

A aplicação iniciará em:
http://localhost:5269/swagger/index.html

## Endpoints da API

### Motos

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/moto` | Lista todas as motos |
| GET | `/api/moto/{id}` | Busca moto por ID |
| POST | `/api/moto` | Cadastra nova moto |
| PUT | `/api/moto/{id}` | Atualiza moto |
| DELETE | `/api/moto/{id}` | Remove moto |

### Pessoas

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/pessoa` | Lista todas as pessoas |
| GET | `/api/pessoa/{id}` | Busca pessoa por ID |
| POST | `/api/pessoa` | Cadastra nova pessoa |
| PUT | `/api/pessoa/{id}` | Atualiza pessoa |
| DELETE | `/api/pessoa/{id}` | Remove pessoa |

### Movimentações

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/movimentacao` | Lista todas as movimentações |
| GET | `/api/movimentacao/{id}` | Busca movimentação por ID |
| POST | `/api/movimentacao` | Cadastra nova movimentação |
| PUT | `/api/movimentacao/{id}` | Atualiza movimentação |
| DELETE | `/api/movimentacao/{id}` | Remove movimentação |

## Exemplos de Requisições

### Cadastrar uma Moto (POST)

```bash
POST http://localhost:5000/api/moto
Content-Type: application/json

{
  "placa": "ABC-1234",
  "modelo": "Honda CG 160",
  "status": "Disponível"
}
```

### Cadastrar uma Pessoa (POST)

```bash
POST http://localhost:5000/api/pessoa
Content-Type: application/json

{
  "nome": "João Silva",
  "cargo": "Mecânico"
}
```

### Cadastrar uma Movimentação (POST)

```bash
POST http://localhost:5000/api/movimentacao
Content-Type: application/json

{
  "motoId": 1,
  "pessoaId": 1,
  "destino": "Oficina Principal",
  "entrada": "2024-01-20T09:00:00"
}
```

### Atualizar Status de Movimentação (PUT)

```bash
PUT http://localhost:5000/api/movimentacao/1
Content-Type: application/json

{
  "id": 1,
  "motoId": 1,
  "pessoaId": 1,
  "destino": "Oficina Principal - Finalizado",
  "entrada": "2024-01-20T09:00:00",
  "saida": "2024-01-20T17:00:00"
}
```

## Testando a API

### Swagger UI

Acesse a documentação interativa:
```
http://localhost:5000/swagger
```

O Swagger permite testar todos os endpoints diretamente pelo navegador.

### Postman

1. Importe a coleção `Mottu-PatioAPI-Completa.postman_collection.json`
2. Configure a variável `baseUrl` para `http://localhost:5000`
3. Execute os testes na seguinte ordem:
   - GET para verificar dados existentes
   - POST para criar novos registros
   - PUT para atualizar
   - DELETE para remover

## Verificando o Banco de Dados

### Consultas úteis

```sql
-- Ver todas as motos
SELECT * FROM MOTO ORDER BY ID;

-- Ver todas as pessoas
SELECT * FROM PESSOA ORDER BY ID;

-- Ver todas as movimentações
SELECT * FROM MOVIMENTACAO ORDER BY ID;

-- Relatório completo de movimentações
SELECT 
    m.ID,
    p.NOME AS PESSOA,
    mo.PLACA,
    mo.MODELO,
    m.DESTINO,
    m.ENTRADA,
    m.SAIDA
FROM MOVIMENTACAO m
JOIN PESSOA p ON m.PESSOA_ID = p.ID
JOIN MOTO mo ON m.MOTO_ID = mo.ID
ORDER BY m.ID;

-- Contar registros
SELECT 'MOTO' AS TABELA, COUNT(*) AS TOTAL FROM MOTO
UNION ALL
SELECT 'PESSOA' AS TABELA, COUNT(*) AS TOTAL FROM PESSOA
UNION ALL
SELECT 'MOVIMENTACAO' AS TABELA, COUNT(*) AS TOTAL FROM MOVIMENTACAO;
```

## Estrutura das Entidades

### Moto
```csharp
{
  "id": 1,
  "placa": "ABC-1234",
  "modelo": "Honda CG 160",
  "status": "Disponível"
}
```

### Pessoa
```csharp
{
  "id": 1,
  "nome": "João Silva",
  "cargo": "Mecânico"
}
```

### Movimentacao
```csharp
{
  "id": 1,
  "motoId": 1,
  "pessoaId": 1,
  "destino": "Oficina Principal",
  "entrada": "2024-01-20T09:00:00",
  "saida": "2024-01-20T17:00:00"
}
```

## Solução de Problemas

### Erro de conexão com Oracle
- Verifique se as credenciais estão corretas no `appsettings.json`
- Confirme se o servidor Oracle está acessível: `oracle.fiap.com.br:1521/ORCL`
- Teste a conexão via SQL Developer

### Erro ao compilar
```bash
dotnet clean
dotnet restore
dotnet build
```

### Porta já em uso
Altere a porta no arquivo `launchSettings.json` ou use:
```bash
dotnet run --urls "http://localhost:5555"
```

### Tabelas não encontradas
Execute novamente o script SQL completo para recriar as tabelas.

## Autores

- Projeto desenvolvido para a disciplina de .NET da FIAP
- RM: 556221

## Links Importantes

- Swagger: `http://localhost:5000/swagger`
- API Base: `http://localhost:5000/api/`
- Documentação Oracle: https://docs.oracle.com/en/database/
- Entity Framework Core: https://docs.microsoft.com/ef/core/

## Licença

Este projeto foi desenvolvido para fins educacionais.
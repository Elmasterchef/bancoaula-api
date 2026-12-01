# BancoAula API - Gestão Bancária

## Sobre o Projeto

A **BancoAula API** é uma Web API RESTful construída em .NET 10 com Entity Framework Core e SQL Server. Ela é o motor de back-end do BancoAula e centraliza as regras do negócio: cadastro de agências, clientes e contas, depósitos, saques, transferências, extrato, empréstimos com parcelas e cartão de crédito com fatura.

O banco de dados parte do modelo **BancoAula** usado nas aulas (Agência, Cliente, Conta e Transação) e foi estendido com Empréstimo, Parcela, Cartão e CompraCartao.

Projeto final do Módulo 01 do curso Desenvolvedor(a) Back End .NET.

## Tecnologias Utilizadas

- .NET 10 / ASP.NET Core Web API (Controllers)
- Entity Framework Core 10 (Fluent API + Migrations)
- SQL Server (testado no SQL Server 2025 Express)
- Swagger / OpenAPI (Swashbuckle)

## Estrutura do Projeto

```
├── BancoAula.sln
├── database/
│   └── script.sql            --> script do banco gerado pelas migrations
└── src/BancoAula.Api/
    ├── Controllers/          --> rotas HTTP e status codes
    ├── Services/             --> regras de negócio e validações
    │   └── Interfaces/
    ├── Repositories/         --> acesso a dados com EF Core
    │   └── Interfaces/
    ├── Dtos/                 --> objetos de entrada e saída da API
    ├── Models/
    │   ├── Entities/         --> Agencia, Cliente, Conta, Transacao, Emprestimo, Parcela, Cartao, CompraCartao
    │   └── Enums/            --> TipoConta, TipoTransacao, StatusEmprestimo, StatusParcela, StatusCartao
    ├── Exceptions/           --> exceções de negócio (NaoEncontrado, Conflito, RegraNegocio, SaldoInsuficiente...)
    ├── Middlewares/          --> ExceptionHandlingMiddleware
    ├── Data/                 --> BancoContext, SeedData e Migrations
    └── Program.cs            --> injeção de dependência, middlewares e Swagger
```

## Arquitetura em Camadas

O fluxo de toda requisição é **Controller → Service → Repository**.

- **Controllers**: recebem a requisição, chamam o service e devolvem o status code adequado. Não têm regra de negócio.
- **Services**: aplicam as regras de negócio (saldo, status da conta, limites, faixas de valores) e lançam exceções de negócio quando alguma regra não é atendida.
- **Repositories**: fazem só a comunicação com o SQL Server através do `BancoContext`.
- **Middlewares**: o `ExceptionHandlingMiddleware` captura qualquer exceção e devolve um JSON padronizado (`ProblemDetails`), sem stack trace.
- **Program.cs**: registra o `BancoContext` e todos os services e repositories com `AddScoped`, sempre pela interface.

## Como Executar a Aplicação

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- SQL Server em execução (SQL Server Express, LocalDB ou Docker)
- Ferramenta `dotnet-ef`:

```bash
dotnet tool install --global dotnet-ef --version 10.0.15
```

### Passo a passo

1. Clone o repositório:

```bash
git clone https://github.com/Elmasterchef/bancoaula-api.git
```

2. Acesse a pasta da API:

```bash
cd bancoaula-api/src/BancoAula.Api
```

3. Confira a connection string em `appsettings.json`. O padrão usa o SQL Server Express local com autenticação do Windows:

```json
"ConnectionStrings": {
  "Padrao": "Server=localhost\\SQLEXPRESS;Database=BancoAula;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

> Usando LocalDB: `Server=(localdb)\\MSSQLLocalDB;Database=BancoAula;Trusted_Connection=True;TrustServerCertificate=True;`
>
> Usando Docker: `Server=localhost,1433;Database=BancoAula;User Id=sa;Password=SUA_SENHA;TrustServerCertificate=True;`

4. Restaure os pacotes e compile o projeto (sem isso o `dotnet ef` não consegue ler o projeto num clone novo):

```bash
dotnet build
```

5. Crie o banco de dados aplicando as migrations (já cria as tabelas e a carga inicial de dados):

```bash
dotnet ef database update
```

6. Execute a API:

```bash
dotnet run
```

7. Abra o Swagger no navegador: **http://localhost:5000/swagger**

### Alternativa: criar o banco pelo script SQL

O arquivo [`database/script.sql`](database/script.sql) foi gerado com `dotnet ef migrations script` e tem a mesma estrutura das migrations. Para usar, crie um banco vazio chamado `BancoAula` e execute o script nele (pelo SSMS, Azure Data Studio ou `sqlcmd`):

```bash
sqlcmd -S localhost\SQLEXPRESS -E -Q "CREATE DATABASE BancoAula"
sqlcmd -S localhost\SQLEXPRESS -E -d BancoAula -i database/script.sql
```

Para gerar o script de novo depois de alguma migration nova:

```bash
cd src/BancoAula.Api
dotnet ef migrations script -o ../../database/script.sql
```

## Dados Iniciais (Seed)

As migrations já populam o banco com dados para teste. As agências e os clientes 1 e 2 são os mesmos do BancoAula usado em aula; os demais foram acrescentados para ter contas e transações para testar.

**Agências:** 1 - Centro (Campo Grande) e 2 - Moreninhas (Campo Grande)

| Conta | Número  | Tipo     | Cliente        | Agência    | Saldo inicial |
|-------|---------|----------|----------------|------------|---------------|
| 1     | 10001-1 | Corrente | João da Silva  | Centro     | R$ 2.500,00   |
| 2     | 10001-2 | Poupanca | João da Silva  | Centro     | R$ 8.000,00   |
| 3     | 20001-1 | Corrente | Maria Oliveira | Moreninhas | R$ 1.200,00   |
| 4     | 20002-1 | Salario  | Carla Mendes   | Moreninhas | R$ 3.200,00   |
| 5     | 30001-1 | Corrente | Diego Rocha    | Centro     | R$ 450,00     |
| 6     | 30002-1 | Corrente | Eduarda Alves  | Moreninhas | R$ 0,00       |

Cada saldo bate com as transações cadastradas para a conta.

## Regras de Negócio

**Cadastros**
- CPF do cliente e número da conta são únicos (409 Conflict ao repetir).
- Agência com contas e cliente com contas ou empréstimos não podem ser removidos (409).
- Toda conta nasce com saldo zero e ativa.
- Só é possível encerrar conta com saldo zero, sem empréstimo aprovado em aberto e sem cartão ativo (422).

**Operações**
- Valores precisam ser maiores que zero e ter no máximo 2 casas decimais (400).
- Depósito, saque e transferência só em conta ativa (422).
- Saque e transferência exigem saldo suficiente (422 "Saldo insuficiente.").
- Toda movimentação gera uma `Transacao`. A transferência gera duas (enviada e recebida).

**Empréstimos**
- Valor de R$ 500 a R$ 50.000 e de 6 a 48 parcelas (400).
- A conta precisa ser do cliente e estar ativa (422).
- Aprovado se o saldo somado das contas ativas do cliente for de, no mínimo, 10% do valor. Se não for, é gravado como Recusado com o motivo (201 nos dois casos).
- Juros fixos de 2% ao mês e parcelas pela Tabela Price: `Parcela = V * i / (1 - (1 + i)^-n)`. Exemplo: R$ 10.000,00 em 12x = R$ 945,60.
- Parcelas pagas em ordem, sem pagar a mesma duas vezes. Ao pagar a última, o empréstimo vira Quitado.

**Cartão de crédito**
- Só para conta corrente ativa, sem outro cartão ativo, com limite de R$ 500 a R$ 20.000.
- O número tem 16 dígitos, mas a API só mostra os 4 últimos.
- Compras só com cartão ativo e dentro do limite disponível (422). Cada compra reduz o limite.
- O pagamento da fatura debita a conta, marca as compras como pagas e devolve o valor ao limite.
- Cartão pode ser bloqueado e desbloqueado. Cartão bloqueado não aceita compras.

## Principais Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| GET / POST | `/api/agencias` | Lista e cadastra agências |
| GET / PUT / DELETE | `/api/agencias/{id}` | Busca, atualiza e remove agência |
| GET / POST | `/api/clientes` | Lista e cadastra clientes |
| GET / PUT / DELETE | `/api/clientes/{id}` | Busca, atualiza e remove cliente |
| GET | `/api/contas?clienteId=&agenciaId=&tipo=&ativa=` | Lista contas com filtros |
| POST | `/api/contas` | Abre conta |
| GET | `/api/contas/{id}` | Conta com dados do cliente e da agência |
| PATCH | `/api/contas/{id}/encerrar` | Encerra conta |
| POST | `/api/contas/{id}/depositos` | Depósito |
| POST | `/api/contas/{id}/saques` | Saque |
| POST | `/api/transferencias` | Transferência entre contas |
| GET | `/api/contas/{id}/extrato?de=&ate=&tipo=` | Extrato com filtros |
| GET | `/api/emprestimos?clienteId=&status=` | Lista empréstimos |
| POST | `/api/emprestimos` | Solicita empréstimo |
| GET | `/api/emprestimos/{id}` | Empréstimo com parcelas e totais |
| POST | `/api/emprestimos/{id}/parcelas/{numero}/pagamento` | Paga parcela |
| POST | `/api/cartoes` | Emite cartão |
| GET | `/api/cartoes/{id}` | Busca cartão |
| POST | `/api/cartoes/{id}/compras` | Registra compra |
| GET | `/api/cartoes/{id}/fatura?mes=&ano=` | Consulta fatura |
| POST | `/api/cartoes/{id}/faturas/pagamento` | Paga fatura |
| PATCH | `/api/cartoes/{id}/bloquear` | Bloqueia cartão |
| PATCH | `/api/cartoes/{id}/desbloquear` | Desbloqueia cartão |

## Exemplos de Uso

**Abrir conta** - `POST /api/contas`

```json
{
  "clienteId": 3,
  "agenciaId": 2,
  "tipo": "Corrente",
  "numero": "20003-1"
}
```

**Transferência** - `POST /api/transferencias`

```json
{
  "contaOrigemId": 1,
  "contaDestinoId": 3,
  "valor": 250.00
}
```

**Solicitar empréstimo** - `POST /api/emprestimos`

```json
{
  "clienteId": 1,
  "contaId": 1,
  "valorSolicitado": 10000.00,
  "quantidadeParcelas": 12
}
```

**Emitir cartão** - `POST /api/cartoes`

```json
{
  "contaId": 3,
  "nomeImpresso": "Maria Oliveira",
  "limite": 3000.00
}
```

**Pagar fatura** - `POST /api/cartoes/1/faturas/pagamento`

```json
{
  "mes": 12,
  "ano": 2026
}
```

## Tratamento de Erros

Todos os erros saem no formato `ProblemDetails`. Exemplo de saque sem saldo:

```json
{
  "title": "Regra de negócio não atendida",
  "status": 422,
  "detail": "Saldo insuficiente.",
  "instance": "/api/contas/5/saques"
}
```

| Status | Quando acontece |
|--------|-----------------|
| 400 Bad Request | Dados inválidos (campos obrigatórios, faixas de valores, datas) |
| 404 Not Found | Agência, cliente, conta, empréstimo, parcela ou cartão inexistente |
| 409 Conflict | CPF ou número de conta repetido, remoção com vínculos, alteração simultânea |
| 422 Unprocessable Entity | Regra de negócio não atendida (saldo, conta inativa, limite, ordem das parcelas...) |
| 500 Internal Server Error | Erro inesperado (o detalhe vai só para o log) |

## Decisões Técnicas

- **Operações atômicas**: transferência, empréstimo, pagamento de parcela e pagamento de fatura alteram vários registros, mas tudo é gravado com **um único `SaveChangesAsync`**. Os repositories compartilham o mesmo `BancoContext` (Scoped), e o EF Core grava tudo numa transação do banco: ou vai tudo, ou nada.
- **Concorrência**: `Conta` e `Cartao` têm uma coluna `RowVersion`. Se duas requisições alterarem o mesmo saldo ou limite ao mesmo tempo, a segunda recebe 409 em vez de sobrescrever o valor.
- **`Creditar` e `Debitar` na entidade `Conta`**: os dois métodos movimentam o saldo e registram a transação, então toda movimentação gera o seu registro no extrato. As validações continuam nos services.
- **Valores monetários** em `decimal` no C# e `DECIMAL(12,2)` no banco (convenção global no `BancoContext`). A taxa de juros usa `DECIMAL(5,4)`.
- **Enums gravados como texto** no banco e serializados como texto no JSON (ex.: `"Corrente"`).
- **Tabela Price** calculada com `decimal` (sem `double`) para não ter erro de arredondamento.

## Possíveis Melhorias

- Autenticação com ASP.NET Core Identity e JWT, protegendo as rotas de movimentação.
- Testes automatizados (xUnit) para as regras dos services.
- Considerar as dívidas de empréstimos em aberto na análise de crédito, ou limitar a um empréstimo ativo por cliente.
- Paginação nas listagens e no extrato.
- Fechamento automático da fatura por data de vencimento.

## Vídeo de Apresentação

[Clique aqui para assistir ao vídeo de demonstração do projeto](https://link-do-video)

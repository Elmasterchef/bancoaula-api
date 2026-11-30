using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Data;

// Carga inicial para testes e demonstração. Os saldos batem com a soma das transações de cada conta.
public static class SeedData
{
    public static void Popular(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agencia>().HasData(
            new Agencia { Id = 1, Nome = "Agência Centro", Cidade = "Florianópolis" },
            new Agencia { Id = 2, Nome = "Agência Trindade", Cidade = "Florianópolis" },
            new Agencia { Id = 3, Nome = "Agência América", Cidade = "Joinville" }
        );

        modelBuilder.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nome = "Ana Paula Souza", Cpf = "12345678901", Email = "ana.souza@email.com", Cidade = "Florianópolis" },
            new Cliente { Id = 2, Nome = "Bruno Henrique Lima", Cpf = "23456789012", Email = "bruno.lima@email.com", Cidade = "São José" },
            new Cliente { Id = 3, Nome = "Carla Mendes", Cpf = "34567890123", Email = "carla.mendes@email.com", Cidade = "Florianópolis" },
            new Cliente { Id = 4, Nome = "Diego Rocha", Cpf = "45678901234", Email = "diego.rocha@email.com", Cidade = "Joinville" },
            new Cliente { Id = 5, Nome = "Eduarda Alves", Cpf = "56789012345", Email = "eduarda.alves@email.com", Cidade = "Joinville" }
        );

        modelBuilder.Entity<Conta>().HasData(
            new Conta { Id = 1, ClienteId = 1, AgenciaId = 1, Numero = "10001-1", Tipo = TipoConta.Corrente, Saldo = 2500.00m, Ativa = true },
            new Conta { Id = 2, ClienteId = 1, AgenciaId = 1, Numero = "10001-2", Tipo = TipoConta.Poupanca, Saldo = 8000.00m, Ativa = true },
            new Conta { Id = 3, ClienteId = 2, AgenciaId = 2, Numero = "20001-1", Tipo = TipoConta.Corrente, Saldo = 1200.00m, Ativa = true },
            new Conta { Id = 4, ClienteId = 3, AgenciaId = 2, Numero = "20002-1", Tipo = TipoConta.Salario, Saldo = 3200.00m, Ativa = true },
            new Conta { Id = 5, ClienteId = 4, AgenciaId = 3, Numero = "30001-1", Tipo = TipoConta.Corrente, Saldo = 450.00m, Ativa = true },
            new Conta { Id = 6, ClienteId = 5, AgenciaId = 3, Numero = "30002-1", Tipo = TipoConta.Corrente, Saldo = 0.00m, Ativa = true }
        );

        modelBuilder.Entity<Transacao>().HasData(
            new Transacao { Id = 1, ContaId = 1, Descricao = "Depósito inicial", Tipo = TipoTransacao.Deposito, Valor = 3000.00m, DataHora = new DateTime(2026, 11, 2, 9, 0, 0) },
            new Transacao { Id = 2, ContaId = 1, Descricao = "Saque no caixa eletrônico", Tipo = TipoTransacao.Saque, Valor = 500.00m, DataHora = new DateTime(2026, 11, 5, 14, 20, 0) },
            new Transacao { Id = 3, ContaId = 2, Descricao = "Depósito inicial", Tipo = TipoTransacao.Deposito, Valor = 8000.00m, DataHora = new DateTime(2026, 11, 2, 9, 15, 0) },
            new Transacao { Id = 4, ContaId = 3, Descricao = "Depósito inicial", Tipo = TipoTransacao.Deposito, Valor = 1215.00m, DataHora = new DateTime(2026, 11, 3, 10, 0, 0) },
            new Transacao { Id = 5, ContaId = 3, Descricao = "Tarifa de manutenção", Tipo = TipoTransacao.Tarifa, Valor = 15.00m, DataHora = new DateTime(2026, 11, 10, 8, 0, 0) },
            new Transacao { Id = 6, ContaId = 4, Descricao = "Crédito de salário", Tipo = TipoTransacao.Deposito, Valor = 3200.00m, DataHora = new DateTime(2026, 11, 5, 7, 0, 0) },
            new Transacao { Id = 7, ContaId = 5, Descricao = "Depósito inicial", Tipo = TipoTransacao.Deposito, Valor = 450.00m, DataHora = new DateTime(2026, 11, 6, 16, 45, 0) }
        );
    }
}

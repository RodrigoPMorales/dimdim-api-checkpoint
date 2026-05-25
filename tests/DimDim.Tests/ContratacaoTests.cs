using DimDim.Api.Data;
using DimDim.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DimDim.Tests;

public class ContratacaoTests
{
    private static AppDbContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task DeveCadastrarContratacaoComClienteEProduto()
    {
        await using var context = CriarContexto();

        var cliente = new Cliente
        {
            Nome = "Rodrigo Morales",
            Cpf = "12345678901",
            Email = "rodrigo@email.com"
        };

        var produto = new Produto
        {
            Nome = "Empréstimo Pessoal",
            Tipo = "EMPRESTIMO",
            TaxaJuros = 2.5m,
            Ativo = true
        };

        context.Clientes.Add(cliente);
        context.Produtos.Add(produto);
        await context.SaveChangesAsync();

        var contratacao = new Contratacao
        {
            ClienteId = cliente.Id,
            ProdutoId = produto.Id,
            Valor = 1500m,
            QuantidadeParcelas = 12,
            Status = "PENDENTE"
        };

        context.Contratacoes.Add(contratacao);
        await context.SaveChangesAsync();

        var resultado = await context.Contratacoes
            .Include(c => c.Cliente)
            .Include(c => c.Produto)
            .FirstOrDefaultAsync();

        Assert.NotNull(resultado);
        Assert.Equal("Rodrigo Morales", resultado!.Cliente!.Nome);
        Assert.Equal("Empréstimo Pessoal", resultado.Produto!.Nome);
    }

    [Fact]
    public async Task DeveAtualizarStatusDaContratacao()
    {
        await using var context = CriarContexto();

        var cliente = new Cliente
        {
            Nome = "Cliente Teste",
            Cpf = "11122233344",
            Email = "cliente@email.com"
        };

        var produto = new Produto
        {
            Nome = "Cartão",
            Tipo = "CARTAO",
            Ativo = true
        };

        context.Clientes.Add(cliente);
        context.Produtos.Add(produto);
        await context.SaveChangesAsync();

        var contratacao = new Contratacao
        {
            ClienteId = cliente.Id,
            ProdutoId = produto.Id,
            Valor = 500m,
            QuantidadeParcelas = 5,
            Status = "PENDENTE"
        };

        context.Contratacoes.Add(contratacao);
        await context.SaveChangesAsync();

        contratacao.Status = "APROVADA";
        await context.SaveChangesAsync();

        var contratacaoAtualizada = await context.Contratacoes.FindAsync(contratacao.Id);

        Assert.NotNull(contratacaoAtualizada);
        Assert.Equal("APROVADA", contratacaoAtualizada!.Status);
    }
}

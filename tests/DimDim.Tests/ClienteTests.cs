using DimDim.Api.Data;
using DimDim.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DimDim.Tests;

public class ClienteTests
{
    private static AppDbContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task DeveCadastrarCliente()
    {
        await using var context = CriarContexto();

        var cliente = new Cliente
        {
            Nome = "Rodrigo Morales",
            Cpf = "12345678901",
            Email = "rodrigo@email.com",
            Telefone = "11999999999"
        };

        context.Clientes.Add(cliente);
        await context.SaveChangesAsync();

        var total = await context.Clientes.CountAsync();

        Assert.Equal(1, total);
    }

    [Fact]
    public async Task DeveBuscarClientePorCpf()
    {
        await using var context = CriarContexto();

        context.Clientes.Add(new Cliente
        {
            Nome = "Maria Silva",
            Cpf = "98765432100",
            Email = "maria@email.com"
        });

        await context.SaveChangesAsync();

        var cliente = await context.Clientes.FirstOrDefaultAsync(c => c.Cpf == "98765432100");

        Assert.NotNull(cliente);
        Assert.Equal("Maria Silva", cliente!.Nome);
    }
}

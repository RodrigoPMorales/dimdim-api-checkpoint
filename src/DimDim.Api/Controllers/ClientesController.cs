using DimDim.Api.Data;
using DimDim.Api.Dtos;
using DimDim.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DimDim.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClientesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClienteResponseDto>>> GetAll()
    {
        var clientes = await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .Select(c => new ClienteResponseDto(
                c.Id,
                c.Nome,
                c.Cpf,
                c.Email,
                c.Telefone,
                c.CriadoEm
            ))
            .ToListAsync();

        return Ok(clientes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteResponseDto>> GetById(int id)
    {
        var cliente = await _context.Clientes
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new ClienteResponseDto(
                c.Id,
                c.Nome,
                c.Cpf,
                c.Email,
                c.Telefone,
                c.CriadoEm
            ))
            .FirstOrDefaultAsync();

        if (cliente is null)
            return NotFound(new { mensagem = "Cliente não encontrado." });

        return Ok(cliente);
    }

    [HttpPost]
    public async Task<ActionResult<ClienteResponseDto>> Create(ClienteRequestDto dto)
    {
        var cpfJaExiste = await _context.Clientes.AnyAsync(c => c.Cpf == dto.Cpf);

        if (cpfJaExiste)
            return BadRequest(new { mensagem = "Já existe um cliente com este CPF." });

        var cliente = new Cliente
        {
            Nome = dto.Nome,
            Cpf = dto.Cpf,
            Email = dto.Email,
            Telefone = dto.Telefone
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        var response = new ClienteResponseDto(
            cliente.Id,
            cliente.Nome,
            cliente.Cpf,
            cliente.Email,
            cliente.Telefone,
            cliente.CriadoEm
        );

        return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ClienteRequestDto dto)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente is null)
            return NotFound(new { mensagem = "Cliente não encontrado." });

        var cpfJaExiste = await _context.Clientes
            .AnyAsync(c => c.Cpf == dto.Cpf && c.Id != id);

        if (cpfJaExiste)
            return BadRequest(new { mensagem = "Já existe outro cliente com este CPF." });

        cliente.Nome = dto.Nome;
        cliente.Cpf = dto.Cpf;
        cliente.Email = dto.Email;
        cliente.Telefone = dto.Telefone;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente is null)
            return NotFound(new { mensagem = "Cliente não encontrado." });

        var possuiContratacao = await _context.Contratacoes.AnyAsync(c => c.ClienteId == id);

        if (possuiContratacao)
            return BadRequest(new { mensagem = "Não é possível excluir cliente com contratação cadastrada." });

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

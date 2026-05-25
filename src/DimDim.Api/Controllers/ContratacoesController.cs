using DimDim.Api.Data;
using DimDim.Api.Dtos;
using DimDim.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DimDim.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContratacoesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ContratacoesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContratacaoResponseDto>>> GetAll()
    {
        var contratacoes = await _context.Contratacoes
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Produto)
            .OrderBy(c => c.Id)
            .Select(c => new ContratacaoResponseDto(
                c.Id,
                c.ClienteId,
                c.Cliente!.Nome,
                c.ProdutoId,
                c.Produto!.Nome,
                c.Valor,
                c.QuantidadeParcelas,
                c.Status,
                c.DataContratacao
            ))
            .ToListAsync();

        return Ok(contratacoes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ContratacaoResponseDto>> GetById(int id)
    {
        var contratacao = await _context.Contratacoes
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Produto)
            .Where(c => c.Id == id)
            .Select(c => new ContratacaoResponseDto(
                c.Id,
                c.ClienteId,
                c.Cliente!.Nome,
                c.ProdutoId,
                c.Produto!.Nome,
                c.Valor,
                c.QuantidadeParcelas,
                c.Status,
                c.DataContratacao
            ))
            .FirstOrDefaultAsync();

        if (contratacao is null)
            return NotFound(new { mensagem = "Contratação não encontrada." });

        return Ok(contratacao);
    }

    [HttpPost]
    public async Task<ActionResult<ContratacaoResponseDto>> Create(ContratacaoRequestDto dto)
    {
        var cliente = await _context.Clientes.FindAsync(dto.ClienteId);
        if (cliente is null)
            return BadRequest(new { mensagem = "Cliente informado não existe." });

        var produto = await _context.Produtos.FindAsync(dto.ProdutoId);
        if (produto is null)
            return BadRequest(new { mensagem = "Produto informado não existe." });

        if (!produto.Ativo)
            return BadRequest(new { mensagem = "Produto está inativo." });

        var contratacao = new Contratacao
        {
            ClienteId = dto.ClienteId,
            ProdutoId = dto.ProdutoId,
            Valor = dto.Valor,
            QuantidadeParcelas = dto.QuantidadeParcelas,
            Status = "PENDENTE"
        };

        _context.Contratacoes.Add(contratacao);
        await _context.SaveChangesAsync();

        var response = new ContratacaoResponseDto(
            contratacao.Id,
            contratacao.ClienteId,
            cliente.Nome,
            contratacao.ProdutoId,
            produto.Nome,
            contratacao.Valor,
            contratacao.QuantidadeParcelas,
            contratacao.Status,
            contratacao.DataContratacao
        );

        return CreatedAtAction(nameof(GetById), new { id = contratacao.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateStatus(int id, AtualizarStatusContratacaoDto dto)
    {
        var contratacao = await _context.Contratacoes.FindAsync(id);

        if (contratacao is null)
            return NotFound(new { mensagem = "Contratação não encontrada." });

        var statusPermitidos = new[] { "PENDENTE", "APROVADA", "RECUSADA", "CANCELADA" };

        if (!statusPermitidos.Contains(dto.Status.ToUpper()))
            return BadRequest(new { mensagem = "Status inválido. Use PENDENTE, APROVADA, RECUSADA ou CANCELADA." });

        contratacao.Status = dto.Status.ToUpper();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var contratacao = await _context.Contratacoes.FindAsync(id);

        if (contratacao is null)
            return NotFound(new { mensagem = "Contratação não encontrada." });

        _context.Contratacoes.Remove(contratacao);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

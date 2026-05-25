using DimDim.Api.Data;
using DimDim.Api.Dtos;
using DimDim.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DimDim.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProdutosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProdutoResponseDto>>> GetAll()
    {
        var produtos = await _context.Produtos
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(p => new ProdutoResponseDto(
                p.Id,
                p.Nome,
                p.Tipo,
                p.TaxaJuros,
                p.Ativo,
                p.CriadoEm
            ))
            .ToListAsync();

        return Ok(produtos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProdutoResponseDto>> GetById(int id)
    {
        var produto = await _context.Produtos
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProdutoResponseDto(
                p.Id,
                p.Nome,
                p.Tipo,
                p.TaxaJuros,
                p.Ativo,
                p.CriadoEm
            ))
            .FirstOrDefaultAsync();

        if (produto is null)
            return NotFound(new { mensagem = "Produto não encontrado." });

        return Ok(produto);
    }

    [HttpPost]
    public async Task<ActionResult<ProdutoResponseDto>> Create(ProdutoRequestDto dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome,
            Tipo = dto.Tipo,
            TaxaJuros = dto.TaxaJuros,
            Ativo = dto.Ativo
        };

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        var response = new ProdutoResponseDto(
            produto.Id,
            produto.Nome,
            produto.Tipo,
            produto.TaxaJuros,
            produto.Ativo,
            produto.CriadoEm
        );

        return CreatedAtAction(nameof(GetById), new { id = produto.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProdutoRequestDto dto)
    {
        var produto = await _context.Produtos.FindAsync(id);

        if (produto is null)
            return NotFound(new { mensagem = "Produto não encontrado." });

        produto.Nome = dto.Nome;
        produto.Tipo = dto.Tipo;
        produto.TaxaJuros = dto.TaxaJuros;
        produto.Ativo = dto.Ativo;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);

        if (produto is null)
            return NotFound(new { mensagem = "Produto não encontrado." });

        var possuiContratacao = await _context.Contratacoes.AnyAsync(c => c.ProdutoId == id);

        if (possuiContratacao)
            return BadRequest(new { mensagem = "Não é possível excluir produto com contratação cadastrada." });

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

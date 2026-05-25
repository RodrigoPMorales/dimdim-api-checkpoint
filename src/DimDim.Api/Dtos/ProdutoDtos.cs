using System.ComponentModel.DataAnnotations;

namespace DimDim.Api.Dtos;

public record ProdutoRequestDto(
    [Required, MaxLength(120)] string Nome,
    [Required, MaxLength(50)] string Tipo,
    decimal? TaxaJuros,
    bool Ativo
);

public record ProdutoResponseDto(
    int Id,
    string Nome,
    string Tipo,
    decimal? TaxaJuros,
    bool Ativo,
    DateTime CriadoEm
);

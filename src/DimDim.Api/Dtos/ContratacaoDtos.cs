using System.ComponentModel.DataAnnotations;

namespace DimDim.Api.Dtos;

public record ContratacaoRequestDto(
    [Required] int ClienteId,
    [Required] int ProdutoId,
    [Range(1, double.MaxValue)] decimal Valor,
    [Range(1, 420)] int QuantidadeParcelas
);

public record AtualizarStatusContratacaoDto(
    [Required, MaxLength(30)] string Status
);

public record ContratacaoResponseDto(
    int Id,
    int ClienteId,
    string NomeCliente,
    int ProdutoId,
    string NomeProduto,
    decimal Valor,
    int QuantidadeParcelas,
    string Status,
    DateTime DataContratacao
);

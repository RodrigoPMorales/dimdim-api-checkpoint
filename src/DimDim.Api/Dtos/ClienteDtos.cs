using System.ComponentModel.DataAnnotations;

namespace DimDim.Api.Dtos;

public record ClienteRequestDto(
    [Required, MaxLength(120)] string Nome,
    [Required, MaxLength(14)] string Cpf,
    [Required, EmailAddress, MaxLength(120)] string Email,
    [MaxLength(20)] string? Telefone
);

public record ClienteResponseDto(
    int Id,
    string Nome,
    string Cpf,
    string Email,
    string? Telefone,
    DateTime CriadoEm
);

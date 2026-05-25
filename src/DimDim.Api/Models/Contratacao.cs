namespace DimDim.Api.Models;

public class Contratacao
{
    public int Id { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public int ProdutoId { get; set; }
    public Produto? Produto { get; set; }

    public decimal Valor { get; set; }
    public int QuantidadeParcelas { get; set; }
    public string Status { get; set; } = "PENDENTE";
    public DateTime DataContratacao { get; set; } = DateTime.UtcNow;
}

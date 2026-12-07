using System.ComponentModel.DataAnnotations;

namespace SistemaEquipe.Models;

public class Produto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe a descrição.")]
    [StringLength(100)]
    public string Descricao { get; set; } = string.Empty;

    [Range(0.01, 999999, ErrorMessage = "Preço inválido.")]
    public decimal Preco { get; set; }

    [Range(0, int.MaxValue)]
    public int Estoque { get; set; }
}

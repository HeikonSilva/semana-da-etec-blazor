using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SemanaDaEtecBlazor.Models;

public class Product
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    // Quantidade atual disponível no estoque
    [Range(0, int.MaxValue)]
    public int QuantityInStock { get; set; }

    // Preço atual de venda do produto
    [Column(TypeName = "decimal(18,2)")]
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;

    // Token de concorrência para evitar overwrite em edições simultâneas
    [Timestamp]
    public byte[]? RowVersion { get; set; }

    // Navegação inversa para saber em quais vendas este produto entrou
    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}
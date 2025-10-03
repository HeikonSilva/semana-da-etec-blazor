using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SemanaDaEtecBlazor.Models;

// Entidade de junção com payload (quantidade e preço unitário no momento da venda)
public class SaleItem
{
    public int SaleId { get; set; }
    public Sale Sale { get; set; } = default!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = default!;

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    // Snapshot do preço do produto no momento da venda
    [Column(TypeName = "decimal(18,2)")]
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal UnitPriceAtSale { get; set; }

    [NotMapped]
    public decimal Subtotal => UnitPriceAtSale * Quantity;
}
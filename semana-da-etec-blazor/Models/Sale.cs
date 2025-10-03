using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SemanaDaEtecBlazor.Models;

public class Sale
{
    public int Id { get; set; }

    // Armazene sempre em UTC para relatórios corretos
    public DateTime DateUtc { get; set; } = DateTime.UtcNow;

    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();

    // Total calculado em memória (evita inconsistência)
    [NotMapped]
    public decimal TotalAmount => Items.Sum(i => i.Subtotal);
}
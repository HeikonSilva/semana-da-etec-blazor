using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SemanaDaEtecBlazor.Models;

namespace SemanaDaEtecBlazor.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Aplica migrations
        await context.Database.MigrateAsync(ct);

        if (!await context.Products.AnyAsync(ct))
        {
            var products = new[]
            {
                new Product { Name = "Caderno Universitário", QuantityInStock = 120, Price = 19.90m },
                new Product { Name = "Caneta Azul",          QuantityInStock = 300, Price = 2.50m  },
                new Product { Name = "Lápis HB",             QuantityInStock = 250, Price = 1.80m  },
                new Product { Name = "Borracha",             QuantityInStock = 180, Price = 3.20m  },
                new Product { Name = "Mochila Escolar",      QuantityInStock = 40,  Price = 129.90m},
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync(ct);
        }

        if (!await context.Sales.AnyAsync(ct))
        {
            // Cria uma venda de exemplo usando parte do estoque
            var caneta = await context.Products.FirstAsync(p => p.Name == "Caneta Azul", ct);
            var caderno = await context.Products.FirstAsync(p => p.Name == "Caderno Universitário", ct);

            var sale = new Sale
            {
                DateUtc = DateTime.UtcNow,
                Items =
                {
                    new SaleItem
                    {
                        ProductId = caneta.Id,
                        Quantity = 5,
                        UnitPriceAtSale = caneta.Price
                    },
                    new SaleItem
                    {
                        ProductId = caderno.Id,
                        Quantity = 2,
                        UnitPriceAtSale = caderno.Price
                    }
                }
            };

            // Atualiza estoque (regra simples)
            foreach (var item in sale.Items)
            {
                var product = await context.Products.FindAsync([item.ProductId], ct) ?? throw new InvalidOperationException("Produto não encontrado.");
                if (product.QuantityInStock < item.Quantity)
                    throw new InvalidOperationException($"Estoque insuficiente para '{product.Name}'.");
                product.QuantityInStock -= item.Quantity;
            }

            context.Sales.Add(sale);
            await context.SaveChangesAsync(ct);
        }
    }
}
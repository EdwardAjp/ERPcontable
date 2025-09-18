using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Contracts;
using Domain.Entities;
using Domain.Taxes;
using Infrastructure.Persistence;

namespace Infrastructure.Taxes;

// Estrategia simple: busca la tasa vigente por TaxCode y fecha, multiplica base por tasa (ITBIS)
public class DrTaxStrategy : ITaxStrategy
{
    private readonly AppDbContext _db;

    public DrTaxStrategy(AppDbContext db) => _db = db;

    public TaxResult Calculate(Invoice invoice, DateOnly onDate)
    {
        var result = new TaxResult();

        // Pre-cargar tasas por TaxCode para esta fecha
        var rates = _db.TaxRates
            .Where(r => (r.ValidFrom <= onDate) && (r.ValidTo == null || r.ValidTo >= onDate))
            .ToList()
            .GroupBy(r => r.TaxCodeId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.ValidFrom).First().Rate);

        foreach (var line in invoice.Lines)
        {
            var baseTx = Math.Max(0, (line.UnitPriceTx * line.Qty) - line.DiscountTx);

            var rate = rates.TryGetValue(line.TaxCodeId, out var r) ? r : 0m;

            // Guardamos snapshot de la tasa usada
            line.TaxRate = rate;
            line.LineSubtotalTx = Math.Round(baseTx, 2, MidpointRounding.AwayFromZero);
            line.LineTaxTx = Math.Round(baseTx * rate, 2, MidpointRounding.AwayFromZero);
            line.LineTotalTx = line.LineSubtotalTx + line.LineTaxTx;

            result.Add(line.TaxCodeId, baseTx, rate);
        }

        invoice.SubtotalTx = invoice.Lines.Sum(l => l.LineSubtotalTx);
        invoice.TaxTx = invoice.Lines.Sum(l => l.LineTaxTx);
        invoice.TotalTx = invoice.Lines.Sum(l => l.LineTotalTx);

        // Conversión a moneda funcional (Fx)
        invoice.SubtotalFx = Math.Round(invoice.SubtotalTx * invoice.ExchangeRate, 2);
        invoice.TaxFx = Math.Round(invoice.TaxTx * invoice.ExchangeRate, 2);
        invoice.TotalFx = Math.Round(invoice.TotalTx * invoice.ExchangeRate, 2);

        return result;
    }
}

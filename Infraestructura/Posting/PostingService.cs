using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Contracts;
using Domain.Entities;
using Infrastructure.Persistence;

namespace Infrastructure.Posting;

public class PostingService : IPostingService
{
    private readonly AppDbContext _db;
    public PostingService(AppDbContext db) => _db = db;

    public Journal PostSalesInvoice(Invoice inv, PostingMap map)
    {
        // Validaciones mínimas
        if (inv.DocType != "AR") throw new InvalidOperationException("Solo AR en este posting simple.");
        if (inv.Status == "Posted") throw new InvalidOperationException("Factura ya posteada.");

        var j = new Journal
        {
            Id = Guid.NewGuid(),
            CompanyId = inv.CompanyId,
            Number = $"AS-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Date = inv.Date,
            Source = "AR",
            Status = "Posted",
            CurrencyTx = inv.CurrencyTx,
            CurrencyFx = inv.CurrencyFx,
            ExchangeRate = inv.ExchangeRate
        };

        // DR CxC (Total)
        j.Lines.Add(new JournalLine
        {
            Id = Guid.NewGuid(),
            JournalId = j.Id,
            LineNo = 1,
            AccountId = map.Accounts.Receivables,
            Description = $"Factura {inv.DocNo}",
            Debit = inv.TotalFx,
            Credit = 0m
        });

        // CR Ingresos (Subtotal)
        j.Lines.Add(new JournalLine
        {
            Id = Guid.NewGuid(),
            JournalId = j.Id,
            LineNo = 2,
            AccountId = map.Accounts.Revenue,
            Description = "Ingresos",
            Debit = 0m,
            Credit = inv.SubtotalFx
        });

        // CR Impuesto trasladado (ITBIS por pagar)
        if (inv.TaxFx > 0)
        {
            j.Lines.Add(new JournalLine
            {
                Id = Guid.NewGuid(),
                JournalId = j.Id,
                LineNo = 3,
                AccountId = map.Accounts.TaxOutput,
                Description = "ITBIS ventas",
                Debit = 0m,
                Credit = inv.TaxFx
            });
        }

        j.TotalDebit = j.Lines.Sum(l => l.Debit);
        j.TotalCredit = j.Lines.Sum(l => l.Credit);
        if (j.TotalDebit != j.TotalCredit)
            throw new InvalidOperationException("Asiento desbalanceado.");

        // Persistimos
        _db.Journals.Add(j);
        inv.Status = "Posted";
        _db.SaveChanges();

        return j;
    }
}


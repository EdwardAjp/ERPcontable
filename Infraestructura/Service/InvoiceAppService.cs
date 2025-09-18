using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Invoices;
using Domain.Contracts;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class InvoiceAppService : IInvoiceAppService
{
    private readonly AppDbContext _db;
    private readonly ITaxStrategy _tax;
    private readonly IPostingService _posting;

    public InvoiceAppService(AppDbContext db, ITaxStrategy tax, IPostingService posting)
    {
        _db = db; _tax = tax; _posting = posting;
    }

    public async Task<Invoice> CreateDraftAsync(CreateInvoiceDto dto, CancellationToken ct)
    {
        var inv = new Invoice
        {
            Id = Guid.NewGuid(),
            CompanyId = dto.CompanyId,
            DocNo = dto.DocNo,
            DocType = dto.DocType,
            PartnerId = dto.PartnerId,
            Date = dto.Date,
            DueDate = dto.DueDate,
            Status = "Draft",
            CurrencyTx = dto.CurrencyTx,
            CurrencyFx = dto.CurrencyFx,
            ExchangeRate = dto.ExchangeRate
        };

        int i = 1;
        foreach (var l in dto.Lines)
        {
            inv.Lines.Add(new InvoiceLine
            {
                Id = Guid.NewGuid(),
                InvoiceId = inv.Id,
                LineNo = i++,
                Description = l.Description,
                Qty = l.Qty,
                UnitPriceTx = l.UnitPriceTx,
                DiscountTx = l.DiscountTx,
                TaxCodeId = l.TaxCodeId
            });
        }

        _db.Invoices.Add(inv);
        await _db.SaveChangesAsync(ct);
        return inv;
    }

    public async Task<Invoice> CalculateTaxesAsync(Guid invoiceId, CancellationToken ct)
    {
        var inv = await _db.Invoices
            .Include(x => x.Lines)
            .FirstAsync(x => x.Id == invoiceId, ct);

        _tax.Calculate(inv, inv.Date);
        await _db.SaveChangesAsync(ct);
        return inv;
    }

    public async Task<(Invoice invoice, Guid journalId)> PostAsync(Guid invoiceId, CancellationToken ct)
    {
        var inv = await _db.Invoices
            .Include(x => x.Lines)
            .FirstAsync(x => x.Id == invoiceId, ct);

        // Mapa de cuentas (en real, viene de configuración por compañía)
        var map = new PostingMap
        {
            Accounts = new PostingAccounts
            {
                Receivables = await GetAccountIdAsync(inv.CompanyId, "1101-CXC"), // Ejemplo
                Revenue = await GetAccountIdAsync(inv.CompanyId, "4101-ING"),
                TaxOutput = await GetAccountIdAsync(inv.CompanyId, "2101-ITBIS-POR-PAGAR")
            }
        };

        var j = _posting.PostSalesInvoice(inv, map);
        return (inv, j.Id);
    }

    private async Task<Guid> GetAccountIdAsync(Guid companyId, string code)
    {
        var acc = await _db.Accounts.FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Code == code);
        if (acc == null) throw new InvalidOperationException($"Falta cuenta {code} para la empresa.");
        return acc.Id;
    }
}

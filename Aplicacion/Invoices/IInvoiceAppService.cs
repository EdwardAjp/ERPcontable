using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;

namespace Application.Invoices;

public interface IInvoiceAppService
{
    Task<Invoice> CreateDraftAsync(CreateInvoiceDto dto, CancellationToken ct);
    Task<Invoice> CalculateTaxesAsync(Guid invoiceId, CancellationToken ct);
    Task<(Invoice invoice, Guid journalId)> PostAsync(Guid invoiceId, CancellationToken ct);
}

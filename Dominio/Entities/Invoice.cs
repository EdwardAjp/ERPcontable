using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Domain.Entities;

public class Invoice
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }

    public string DocNo { get; set; } = default!;
    public string DocType { get; set; } = "AR"; // AR (cliente) / AP (proveedor)
    public Guid PartnerId { get; set; }         // cliente/proveedor

    public DateOnly Date { get; set; }
    public DateOnly? DueDate { get; set; }
    public string Status { get; set; } = "Draft"; // Draft, Approved, Posted, Paid

    public string CurrencyTx { get; set; } = "DOP";
    public string CurrencyFx { get; set; } = "DOP";
    public decimal ExchangeRate { get; set; } = 1m;

    public decimal SubtotalTx { get; set; }
    public decimal TaxTx { get; set; }
    public decimal TotalTx { get; set; }

    public decimal SubtotalFx { get; set; }
    public decimal TaxFx { get; set; }
    public decimal TotalFx { get; set; }

    public List<InvoiceLine> Lines { get; set; } = new();
}

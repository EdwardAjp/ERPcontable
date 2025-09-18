using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class InvoiceLine
{
    public Guid Id { get; set; }
    public Guid InvoiceId { get; set; }
    public int LineNo { get; set; }

    public Guid? ProductId { get; set; }
    public string Description { get; set; } = default!;
    public decimal Qty { get; set; }
    public decimal UnitPriceTx { get; set; }
    public decimal DiscountTx { get; set; } = 0;

    public Guid TaxCodeId { get; set; }
    public decimal TaxRate { get; set; } // redundante (snapshot)

    public decimal LineSubtotalTx { get; set; }
    public decimal LineTaxTx { get; set; }
    public decimal LineTotalTx { get; set; }
}

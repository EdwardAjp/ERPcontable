using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Invoices;

public class CreateInvoiceDto
{
    public Guid CompanyId { get; set; }
    public string DocNo { get; set; } = default!;
    public string DocType { get; set; } = "AR";
    public Guid PartnerId { get; set; }
    public DateOnly Date { get; set; }
    public DateOnly? DueDate { get; set; }

    public string CurrencyTx { get; set; } = "DOP";
    public string CurrencyFx { get; set; } = "DOP";
    public decimal ExchangeRate { get; set; } = 1m;

    public List<CreateInvoiceLineDto> Lines { get; set; } = new();
}

public class CreateInvoiceLineDto
{
    public string Description { get; set; } = default!;
    public decimal Qty { get; set; }
    public decimal UnitPriceTx { get; set; }
    public decimal DiscountTx { get; set; } = 0;
    public Guid TaxCodeId { get; set; }
}

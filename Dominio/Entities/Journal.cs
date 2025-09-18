using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class Journal
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }

    public string Number { get; set; } = default!;
    public DateOnly Date { get; set; }
    public string Source { get; set; } = "MANUAL"; // AR, AP, BANK, MANUAL
    public string Status { get; set; } = "Draft";  // Draft, Posted, Voided

    public string CurrencyTx { get; set; } = "DOP";
    public string CurrencyFx { get; set; } = "DOP";
    public decimal ExchangeRate { get; set; } = 1m;

    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }

    public List<JournalLine> Lines { get; set; } = new();
}

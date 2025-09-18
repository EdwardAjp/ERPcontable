using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class TaxCode
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Code { get; set; } = default!;       // ITBIS_18, EXENTO, etc.
    public string TaxType { get; set; } = "VAT";       // VAT, ISR, WH
    public bool Recoverable { get; set; } = true;
}

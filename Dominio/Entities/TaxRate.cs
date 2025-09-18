using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Domain.Entities;

public class TaxRate
{
    public Guid Id { get; set; }
    public Guid TaxCodeId { get; set; }
    public string CountryCode { get; set; } = "DO";
    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public decimal Rate { get; set; } // 0.18m = 18%
}

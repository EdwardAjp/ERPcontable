using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Domain.Taxes;

public class TaxDetail
{
    public Guid TaxCodeId { get; set; }
    public decimal BaseTx { get; set; }
    public decimal TaxTx { get; set; }
    public decimal Rate { get; set; }
}

public class TaxResult
{
    public List<TaxDetail> Details { get; } = new();
    public decimal TotalBaseTx => Details.Sum(d => d.BaseTx);
    public decimal TotalTaxTx => Details.Sum(d => d.TaxTx);

    public void Add(Guid taxCodeId, decimal baseTx, decimal rate)
    {
        var tax = Math.Round(baseTx * rate, 2, MidpointRounding.AwayFromZero);
        Details.Add(new TaxDetail { TaxCodeId = taxCodeId, BaseTx = baseTx, TaxTx = tax, Rate = rate });
    }
}

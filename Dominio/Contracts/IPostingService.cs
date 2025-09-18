using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;

namespace Domain.Contracts;

public interface IPostingService
{
    Journal PostSalesInvoice(Invoice inv, PostingMap map);
}

public class PostingMap
{
    public PostingAccounts Accounts { get; set; } = new();
}

public class PostingAccounts
{
    public Guid Receivables { get; set; } // CxC
    public Guid Revenue { get; set; }     // Ingresos
    public Guid TaxOutput { get; set; }   // ITBIS por pagar (ventas)
}

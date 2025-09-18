using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class JournalLine
{
    public Guid Id { get; set; }
    public Guid JournalId { get; set; }
    public int LineNo { get; set; }

    public Guid AccountId { get; set; }
    public string? Description { get; set; }

    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
}


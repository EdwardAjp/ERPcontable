using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Domain.Taxes;

namespace Domain.Contracts;

public interface ITaxStrategy
{
    TaxResult Calculate(Invoice invoice, DateOnly onDate);
}

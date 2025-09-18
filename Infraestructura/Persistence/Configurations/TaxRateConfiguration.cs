using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class TaxRateConfiguration : IEntityTypeConfiguration<TaxRate>
{
    public void Configure(EntityTypeBuilder<TaxRate> b)
    {
        b.ToTable("tax_rates");
        b.HasKey(x => x.Id);

        b.Property(x => x.CountryCode).HasMaxLength(2).HasDefaultValue("DO");
        b.Property(x => x.Rate).HasPrecision(9, 6);

        b.HasOne<TaxCode>()
         .WithMany()
         .HasForeignKey(x => x.TaxCodeId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasIndex(x => new { x.TaxCodeId, x.ValidFrom, x.ValidTo });
    }
}

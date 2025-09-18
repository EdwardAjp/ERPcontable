using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> b)
    {
        b.ToTable("invoices");
        b.HasKey(x => x.Id);

        b.Property(x => x.DocNo).HasMaxLength(30).IsRequired();
        b.Property(x => x.DocType).HasMaxLength(2).IsRequired();
        b.Property(x => x.Status).HasMaxLength(20).IsRequired();

        b.Property(x => x.CurrencyTx).HasMaxLength(3).IsRequired();
        b.Property(x => x.CurrencyFx).HasMaxLength(3).IsRequired();
        b.Property(x => x.Date).HasColumnType("date");
        b.Property(x => x.DueDate).HasColumnType("date");

        b.Property(x => x.ExchangeRate).HasPrecision(19, 6);

        b.HasIndex(x => new { x.CompanyId, x.DocNo }).IsUnique();

        b.HasMany(x => x.Lines)
         .WithOne()
         .HasForeignKey(l => l.InvoiceId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}

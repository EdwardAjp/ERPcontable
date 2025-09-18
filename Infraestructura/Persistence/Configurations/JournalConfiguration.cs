using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class JournalConfiguration : IEntityTypeConfiguration<Journal>
{
    public void Configure(EntityTypeBuilder<Journal> b)
    {
        b.ToTable("journals");
        b.HasKey(x => x.Id);

        b.Property(x => x.Number).HasMaxLength(30).IsRequired();
        b.Property(x => x.Source).HasMaxLength(40).IsRequired();
        b.Property(x => x.Status).HasMaxLength(20).IsRequired();
        b.Property(x => x.CurrencyTx).HasMaxLength(3).IsRequired();
        b.Property(x => x.CurrencyFx).HasMaxLength(3).IsRequired();

        b.Property(x => x.Date).HasColumnType("date");
        b.Property(x => x.ExchangeRate).HasPrecision(19, 6);

        b.HasIndex(x => new { x.CompanyId, x.Number }).IsUnique();

        b.HasMany(x => x.Lines)
         .WithOne()
         .HasForeignKey(l => l.JournalId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}

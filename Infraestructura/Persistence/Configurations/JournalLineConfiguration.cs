using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class JournalLineConfiguration : IEntityTypeConfiguration<JournalLine>
{
    public void Configure(EntityTypeBuilder<JournalLine> b)
    {
        b.ToTable("journal_lines");
        b.HasKey(x => x.Id);

        b.Property(x => x.Description).HasMaxLength(300);
        b.HasIndex(x => new { x.JournalId, x.LineNo }).IsUnique();

        b.HasOne<Account>()
         .WithMany()
         .HasForeignKey(x => x.AccountId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}

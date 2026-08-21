using HospitalApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalApp.Infrastructure.Persistence.Configurations
{
    public class HospitalConfiguration : IEntityTypeConfiguration<Hospital>
    {
        public void Configure(EntityTypeBuilder<Hospital> builder)
        {
            builder.Property(h => h.Name)
                .HasColumnType("nvarchar(150)")
                .IsRequired();
            builder.Property(h => h.City)
                .HasColumnType("nvarchar(100)")
                .IsRequired();
            builder.Property(h => h.District)
                .HasColumnType("nvarchar(100)")
                .IsRequired();
        }
    }
}

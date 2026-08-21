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
    public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.Property(m => m.FullName)
                .HasColumnType("nvarchar(100)")
                .IsRequired();
            builder.HasOne(m => m.Hospital)
                .WithMany()
                .HasForeignKey(m => m.HospitalID)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            
        }
    }
}

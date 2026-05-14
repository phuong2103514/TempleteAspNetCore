using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pratice.Models;

namespace Pratice.Configurations
{
    public class AppointmentsConfiguration : IEntityTypeConfiguration<Appointments>
    {
        public void Configure(EntityTypeBuilder<Appointments> builder)
        {
            builder.ToTable("Appointments");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.PatientName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(a => a.DoctorName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(a => a.AppointmentDate)
                   .IsRequired();

            builder.Property(a => a.PhoneNumber)
                   .IsRequired()
                   .HasColumnType("varchar(15)");

            builder.Property(a => a.Status)
                    .IsRequired()
                    .HasMaxLength(50);

            builder.Property(a => a.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}

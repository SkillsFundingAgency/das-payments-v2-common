using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SFA.DAS.Payments.Model.Core.Entities;

namespace SFA.DAS.Payments.Application.Data.Configurations
{
    public class EmploymentValidationStatusConfiguration : IEntityTypeConfiguration<EmploymentValidationStatusModel>
    {
        public void Configure(EntityTypeBuilder<EmploymentValidationStatusModel> builder)
        {
            builder.ToTable("EmploymentValidationStatus", "Payments2");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("Id").IsRequired();
            builder.Property(x => x.Description).HasColumnName("Description").HasMaxLength(255).IsRequired();
        }
    }
}

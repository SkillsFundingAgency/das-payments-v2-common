using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SFA.DAS.Payments.Model.Core.Entities;

namespace SFA.DAS.Payments.Application.Data.Configurations
{
    public class ApprenticeshipEmploymentVerificationHistoryConfiguration : IEntityTypeConfiguration<ApprenticeshipEmploymentVerificationHistoryModel>
    {
        public void Configure(EntityTypeBuilder<ApprenticeshipEmploymentVerificationHistoryModel> builder)
        {
            builder.ToTable("ApprenticeshipEmploymentVerificationHistory", "Payments2");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).HasColumnName("Id").UseIdentityColumn().IsRequired();
            builder.Property(x => x.ApprenticeshipId).HasColumnName("ApprenticeshipId").IsRequired();
            builder.Property(x => x.PreEmploymentStatus).HasColumnName("PreEmploymentStatus").IsRequired();
            builder.Property(x => x.PreEmploymentCorrelationId).HasColumnName("PreEmploymentCorrelationId");
            builder.Property(x => x.FirstHiringGrantStatus).HasColumnName("FirstHiringGrantStatus").IsRequired();
            builder.Property(x => x.FirstHiringGrantCorrelationId).HasColumnName("FirstHiringGrantCorrelationId");
            builder.Property(x => x.SecondHiringGrantStatus).HasColumnName("SecondHiringGrantStatus").IsRequired();
            builder.Property(x => x.SecondHiringGrantCorrelationId).HasColumnName("SecondHiringGrantCorrelationId");
            builder.Property(x => x.CreationDate).HasColumnName("CreationDate").IsRequired();
            builder.Property(x => x.UpdateDate).HasColumnName("UpdateDate").IsRequired();

            builder.HasOne<ApprenticeshipModel>().WithMany().HasForeignKey(x => x.ApprenticeshipId);
            builder.HasOne<EmploymentValidationStatusModel>().WithMany().HasForeignKey(x => x.PreEmploymentStatus);
            builder.HasOne<EmploymentValidationStatusModel>().WithMany().HasForeignKey(x => x.FirstHiringGrantStatus);
            builder.HasOne<EmploymentValidationStatusModel>().WithMany().HasForeignKey(x => x.SecondHiringGrantStatus);
        }
    }
}

using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.Property(p => p.CreatedAt)
               .HasDefaultValueSql("GETDATE()");
        builder.Property(p => p.Price).HasPrecision(18, 2);

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Plan_DurationDays", "[DurationDays] BETWEEN 1 AND 365"));
    }
}
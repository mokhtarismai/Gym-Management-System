using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configurations;

public class TrainerConfiguration : GymUserConfiguration<Trainer>,
    IEntityTypeConfiguration<Trainer>
{
    public override void Configure(EntityTypeBuilder<Trainer> builder)
    {
        base.Configure(builder);

        builder.Property(t => t.CreatedAt)
               .HasDefaultValueSql("GETDATE()");
    }
}
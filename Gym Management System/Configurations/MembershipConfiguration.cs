using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configurations;

public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.CreatedAt)
               .HasDefaultValueSql("GETDATE()");


        builder.HasOne(m => m.Plan)
               .WithMany(p => p.Memberships)
               .HasForeignKey(m => m.PlanId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
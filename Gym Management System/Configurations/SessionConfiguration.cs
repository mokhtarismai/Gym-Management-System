using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.Property(s=> s.CreatedAt)
               .HasDefaultValueSql("GETDATE()");
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Session_Capacity", "[Capacity] BETWEEN 1 AND 25");
            t.HasCheckConstraint("CK_Session_Dates", "[EndDate] > [StartDate]");
        });
    }
}
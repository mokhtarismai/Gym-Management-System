// Configurations/GymUserConfiguration.cs
using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configurations;

public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(u => u.Name)
               .HasColumnType("varchar")
               .HasMaxLength(50);

        builder.Property(u => u.Phone)
               .HasColumnType("varchar")
               .HasMaxLength(11);

        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.Phone).IsUnique();


        builder.ComplexProperty(u => u.Address);

        var name = typeof(T).Name;
        builder.ToTable(t =>
        {
            t.HasCheckConstraint($"CK_{name}_EmailFormat",
                "[Email] LIKE '_%@_%._%'");

            t.HasCheckConstraint($"CK_{name}_PhoneFormat",
                "LEN([Phone]) = 11 AND ([Phone] LIKE '010%' OR [Phone] LIKE '011%' " +
                "OR [Phone] LIKE '012%' OR [Phone] LIKE '015%')");
        });
    }
}
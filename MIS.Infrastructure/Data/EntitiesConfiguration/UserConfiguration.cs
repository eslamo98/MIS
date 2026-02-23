using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MIS.Infrastructure.Data.EntitiesConfiguration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // Configure the User entity
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id)
                .ValueGeneratedOnAdd();
            builder.Property(u => u.UserName).IsRequired().HasMaxLength(50).IsUnicode(true);
            builder.HasIndex(builder => builder.UserName).IsUnique();
            builder.HasIndex(builder => builder.Email).IsUnique();
            builder.Property(u => u.Email).IsRequired().HasMaxLength(100);
            builder.Property(u => u.HashPassword).IsRequired().HasMaxLength(350);
            builder.Property(u => u.Nickname).HasMaxLength(50);
            builder.Property(u => u.PhoneNumber).HasMaxLength(20);
            builder.Property(u => u.NationalId).HasMaxLength(20);
            builder.Property(u => u.Description).HasMaxLength(500);
            builder.Property(u => u.AvatarUrl).HasMaxLength(200);
            builder.Property(u => u.SecurityStamp).HasMaxLength(200);
            //builder.Property(u => u.CreatedAt).HasDefaultValue(DateTime.Now); // this is fixed when making the migration, so we will use the SQL function to set the default value
            builder.Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.Property(u => u.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(u => u.IsActive)
            .HasDefaultValue(true);

            builder.ToTable(t => t.HasCheckConstraint(
                "CK_User_Status",
                "[Status] IN (1,2,3)" // adjust to your enum values
            ));


            // Configure the relationship with UserRole
            builder.HasMany(u => u.UserRoles)
                   .WithOne(ur => ur.User)
                   .HasForeignKey(ur => ur.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Configure the relationship with UserRole
            builder.HasMany(u => u.UserPermissions)
                   .WithOne(ur => ur.User)
                   .HasForeignKey(ur => ur.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Configure the relationship with RefreshToken
            builder.HasMany(u => u.RefreshTokens)
                   .WithOne(ur => ur.User)
                   .HasForeignKey(ur => ur.UserId)
                   .OnDelete(DeleteBehavior.Cascade);


        }
    }
}

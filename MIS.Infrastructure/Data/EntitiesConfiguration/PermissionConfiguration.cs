using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MIS.Infrastructure.Data.EntitiesConfiguration
{
    public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd();

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Code)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(p => p.ModuleId)
                .IsRequired();

            builder.Property(p => p.ActionTypeId)
                .IsRequired();

            // Unique indexes
            builder.HasIndex(p => p.Code)
                .IsUnique();

            builder.HasIndex(p => p.Name)
                .IsUnique();

            // Foreign key relationships
            builder.HasOne(p => p.Module)
                .WithMany(m => m.Permissions)
                .HasForeignKey(p => p.ModuleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.ActionType)
                .WithMany(a => a.Permissions)
                .HasForeignKey(p => p.ActionTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.RolePermissions)
                .WithOne(rp => rp.Permission)
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure the relationship with UserPermission
            builder.HasMany(p => p.UserPermissions)
                   .WithOne(ur => ur.Permission)
                   .HasForeignKey(ur => ur.PermissionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

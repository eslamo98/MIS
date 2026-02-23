using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MIS.Domain.Entities;

namespace MIS.Infrastructure.Data.EntitiesConfiguration
{
    public class ModuleConfiguration : IEntityTypeConfiguration<Module>
    {
        public void Configure(EntityTypeBuilder<Module> builder)
        {
            builder.HasKey(m => m.Id);
            
            builder.Property(m => m.Id)
                .ValueGeneratedOnAdd();
            
            builder.Property(m => m.Name)
                .IsRequired()
                .HasMaxLength(50);
            
            builder.Property(m => m.DisplayName)
                .IsRequired()
                .HasMaxLength(100);
            
            builder.Property(m => m.Description)
                .HasMaxLength(500);
            
            builder.Property(m => m.OrderIndex)
                .HasDefaultValue(0);

            //// Seed initial data
            //builder.HasData(
            //    new Module { Id = 1, Name = "USER", DisplayName = "Users", Description = "User management module", OrderIndex = 1 },
            //    new Module { Id = 2, Name = "ROLE", DisplayName = "Roles", Description = "Role management module", OrderIndex = 2 },
            //    new Module { Id = 3, Name = "ROLES", DisplayName = "Roles", Description = "Roles management module", OrderIndex = 3 },
            //    new Module { Id = 4, Name = "REPORT", DisplayName = "Reports", Description = "Report management module", OrderIndex = 4 },
            //    new Module { Id = 5, Name = "DASHBOARD", DisplayName = "Dashboard", Description = "Dashboard module", OrderIndex = 5 },
            //    new Module { Id = 6, Name = "SETTING", DisplayName = "Settings", Description = "Settings module", OrderIndex = 6 }
            //);
        }
    }
}

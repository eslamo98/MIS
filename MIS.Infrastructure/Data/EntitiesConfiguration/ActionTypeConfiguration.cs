using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MIS.Domain.Entities;

namespace MIS.Infrastructure.Data.EntitiesConfiguration
{
    public class ActionTypeConfiguration : IEntityTypeConfiguration<ActionType>
    {
        public void Configure(EntityTypeBuilder<ActionType> builder)
        {
            builder.HasKey(a => a.Id);
            
            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd();
            
            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(50);
            
            builder.Property(a => a.DisplayName)
                .IsRequired()
                .HasMaxLength(100);
            
            builder.Property(a => a.Description)
                .HasMaxLength(500);
            
            builder.Property(a => a.OrderIndex)
                .HasDefaultValue(0);

            // Seed initial data
            //builder.HasData(
            //    new ActionType { Id = 1, Name = "CREATE", DisplayName = "Create", Description = "Create action", OrderIndex = 1 },
            //    new ActionType { Id = 2, Name = "READ", DisplayName = "Read", Description = "Read action", OrderIndex = 2 },
            //    new ActionType { Id = 3, Name = "UPDATE", DisplayName = "Update", Description = "Update action", OrderIndex = 3 },
            //    new ActionType { Id = 4, Name = "DELETE", DisplayName = "Delete", Description = "Delete action", OrderIndex = 4 },
            //    new ActionType { Id = 5, Name = "PRINT", DisplayName = "Print", Description = "Print action", OrderIndex = 5 },
            //    new ActionType { Id = 6, Name = "EXPORT", DisplayName = "Export", Description = "Export action", OrderIndex = 6 },
            //    new ActionType { Id = 7, Name = "MANAGE", DisplayName = "Manage", Description = "Manage action", OrderIndex = 7 },
            //    new ActionType { Id = 8, Name = "APPROVE", DisplayName = "Approve", Description = "Approve action", OrderIndex = 8 },
            //    new ActionType { Id = 9, Name = "ASSIGN", DisplayName = "Assign", Description = "Assign action", OrderIndex = 9 }
            //);
        }
    }
}

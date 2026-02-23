using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MIS.Domain.Entities;

namespace MIS.Infrastructure.Data.EntitiesConfiguration
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");

            // Primary Key
            builder.HasKey(rt => rt.Id);

            // Token (must be unique)
            builder.Property(rt => rt.Token)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasIndex(rt => rt.Token)
                .IsUnique();

            // Expiration
            builder.Property(rt => rt.ExpiresAt)
                .IsRequired();

            // CreatedAt
            builder.Property(rt => rt.CreatedAt)
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

            // Revocation
            builder.Property(rt => rt.IsRevoked)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(rt => rt.RevokedAt)
                .IsRequired(false);

            builder.Property(rt => rt.ReplacedByToken)
                .HasMaxLength(500)
                .IsRequired(false);

            // IP tracking
            builder.Property(rt => rt.CreatedByIp)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(rt => rt.RevokedByIp)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.HasCheckConstraint(
                "CK_RefreshToken_ExpiresAfterCreated",
                "[ExpiresAt] > [CreatedAt]"
            );


            // Relationship with User
            builder.HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Performance indexes
            builder.HasIndex(rt => rt.UserId);
            builder.HasIndex(rt => rt.ExpiresAt);
            builder.HasIndex(rt => rt.IsRevoked);
        }
    }
}

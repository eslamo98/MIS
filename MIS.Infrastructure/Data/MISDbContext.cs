using Microsoft.EntityFrameworkCore;
using MIS.Domain.Entities;
using ModuleEntity = MIS.Domain.Entities.Module;
using ActionTypeEntity = MIS.Domain.Entities.ActionType;
using System.Reflection;

namespace MIS.Infrastructure.Data
{
    public class MISDbContext : DbContext
    {
        public MISDbContext(DbContextOptions<MISDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<ModuleEntity> Modules { get; set; }
        public DbSet<ActionTypeEntity> ActionTypes { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply all IEntityTypeConfiguration from this assembly
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}

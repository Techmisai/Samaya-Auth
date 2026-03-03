using iucs.authentication.domain.Entity;
using iucs.authentication.domain.Entity.Common;
using iucs.authentication.domain.Entity.Masters;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace iucs.authentication.domain.Data
{
    public class AuthDbContext : DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<UserModulePermission> UserModulePermissions { get; set; }
        public DbSet<RoleModulePermission> RoleModulePermissions { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<RoleMenuPermission> RoleMenuPermissions { get; set; }
        public DbSet<UserMenuPermission> UserMenuPermissions { get; set; }
        public DbSet<Client> Client { get; set; }
        public DbSet<Configration> Configration { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<SystemInfo> SystemInfo => Set<SystemInfo>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Menu>(entity =>
            {
                entity.ToTable("Menus", "public");
                entity.HasKey(e => e.MenuId);

                entity.HasMany(e => e.Children)
                    .WithOne(e => e.Parent)
                    .HasForeignKey(e => e.ParentId)
                    .OnDelete(DeleteBehavior.Restrict);
                    
                entity.Property(e => e.IsActive).IsRequired();
            });

            modelBuilder.Entity<UserPermission>()
                .HasKey(up => new { up.UserId, up.ProjectId });

            modelBuilder.Entity<UserPermission>()
                .HasOne(up => up.User)
                .WithMany(u => u.UserPermissions)
                .HasForeignKey(up => up.UserId);

            modelBuilder.Entity<UserPermission>()
                .HasOne(up => up.Project)
                .WithMany(p => p.UserPermissions)
                .HasForeignKey(up => up.ProjectId);

            modelBuilder.Entity<Module>()
                .HasOne(m => m.Project)
                .WithMany(p => p.Modules)
                .HasForeignKey(m => m.ProjectId);

            modelBuilder.Entity<UserModulePermission>()
                .HasOne(ump => ump.User)
                .WithMany(u => u.UserModulePermissions)
                .HasForeignKey(ump => ump.UserId);

            modelBuilder.Entity<UserModulePermission>()
                .HasOne(ump => ump.Module)
                .WithMany(m => m.UserModulePermissions)
                .HasForeignKey(ump => ump.ModuleId);

            modelBuilder.Entity<UserModulePermission>()
                .HasOne(ump => ump.Permission)
                .WithMany(p => p.UserModulePermissions)
                .HasForeignKey(ump => ump.PermissionId);

            modelBuilder.Entity<Menu>()
                .HasMany(m => m.Children)
                .WithOne(m => m.Parent)
                .HasForeignKey(m => m.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RolePermission>()
                .HasKey(up => new { up.RoleId, up.ApplicationId });

            modelBuilder.Entity<RolePermission>()
                .HasOne(up => up.Role)
                .WithMany(u => u.RolePermissions)
                .HasForeignKey(up => up.RoleId);

            modelBuilder.Entity<RolePermission>()
                .HasOne(up => up.Application)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(up => up.ApplicationId);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Client)
                .WithMany(c => c.Users)
                .HasForeignKey(u => u.ClientId);

            modelBuilder.Entity<Application>()
                .HasOne(a => a.Client)
                .WithMany(c => c.Applications)
                .HasForeignKey(a => a.ClientId);

            modelBuilder.Entity<UserPermission>()
                .HasOne(up => up.Client)
                .WithMany(c => c.UserPermissions)
                .HasForeignKey(up => up.ClientId);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Client)
                .WithMany(c => c.RolePermissions)
                .HasForeignKey(rp => rp.ClientId);

            modelBuilder.Entity<UserModulePermission>()
                .HasOne(ump => ump.Client)
                .WithMany(c => c.UserModulePermissions)
                .HasForeignKey(ump => ump.ClientId);

            modelBuilder.Entity<RoleModulePermission>()
                .HasOne(rmp => rmp.Client)
                .WithMany(c => c.RoleModulePermissions)
                .HasForeignKey(rmp => rmp.ClientId);

            modelBuilder.Entity<UserMenuPermission>()
                .HasOne(ump => ump.Client)
                .WithMany(c => c.UserMenuPermissions)
                .HasForeignKey(ump => ump.ClientId);

            modelBuilder.Entity<RoleMenuPermission>()
                .HasOne(rmp => rmp.Client)
                .WithMany(c => c.RoleMenuPermissions)
                .HasForeignKey(rmp => rmp.ClientId);
            modelBuilder.Entity<SystemInfo>().HasData(
                new SystemInfo
                {
                    Id = 1,
                    Version = "1.0.0"
                }
            );
        }

    }
}

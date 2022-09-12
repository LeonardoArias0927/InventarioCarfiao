using Finanzauto.Plaza.Application.Models.Identity;
using Finanzauto.Plaza.Domain;
using Finanzauto.Plaza.Identity.Configurations;
using Finanzauto.Plaza.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Finanzauto.Plaza.Identity.Persistence
{

    public class PlazaIdentityContext : IdentityDbContext<ApplicationUser>
    {
        public PlazaIdentityContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.HasDefaultSchema("SIS");

            builder.Entity<ApplicationUser>().ToTable("Users");
            builder.Entity<IdentityRole>().ToTable("Roles");
            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
            builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");

            builder.ApplyConfiguration(new RoleConfiguration());
            builder.ApplyConfiguration(new UserConfiguration());
            builder.ApplyConfiguration(new UserRoleConfiguration());

            builder.Entity<PasswordRecovery>().HasKey(rp => new { rp.RecoveryId });
            builder.Entity<PasswordRecovery>().Ignore(rp => rp.Id);

        }

        public virtual DbSet<RefreshToken> RefreshTokens { get; set; }
        public virtual DbSet<PasswordRecovery> PasswordRecoveries { get; set; }

    }
}

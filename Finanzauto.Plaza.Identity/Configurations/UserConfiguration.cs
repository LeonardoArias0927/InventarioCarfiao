using Finanzauto.Plaza.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finanzauto.Plaza.Identity.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            var hasher = new PasswordHasher<ApplicationUser>();
            builder.HasData(
                new ApplicationUser
                {
                    Id = "8113E511-2B51-43A6-AE54-87FEE00C9546",
                    Email = "admin@gmail.com",
                    NormalizedEmail = "ADMIN@GMAIL.COM",
                    Name = "Usuario",
                    LastName = "Admin",
                    UserName = "10102103",
                    PasswordHash = hasher.HashPassword(null, "U53rPl424*"),
                    EmailConfirmed = true
                },
                new ApplicationUser
                {
                    Id = "F9225B41-479A-4FF5-B06D-8FAD2C322094",
                    Email = "provider@gmail.com",
                    NormalizedEmail = "PROVIDER@GMAIL.COM",
                    Name = "Usuario",
                    LastName = "Provider",
                    UserName = "10203104",
                    PasswordHash = hasher.HashPassword(null, "U53rPl424*"),
                    EmailConfirmed = true
                },
                new ApplicationUser
                {
                    Id = "30627936-ad51-4640-b492-88d8c3f0690d",
                    Email = "manager@gmail.com",
                    NormalizedEmail = "MANAGER@GMAIL.COM",
                    Name = "Manager",
                    LastName = "carfiao",
                    UserName = "10206106",
                    PasswordHash = hasher.HashPassword(null, "U53rPl424*"),
                    EmailConfirmed = true
                }
            );
        }
    }
}

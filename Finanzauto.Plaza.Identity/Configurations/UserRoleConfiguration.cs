using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finanzauto.Plaza.Identity.Configurations
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
        {
            builder.HasData(
                new IdentityUserRole<string>
                {
                    RoleId = "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                    UserId = "8113E511-2B51-43A6-AE54-87FEE00C9546"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "2AFAAFDE-163C-4380-9705-507EEE6E66CA",
                    UserId = "F9225B41-479A-4FF5-B06D-8FAD2C322094"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "0FEDD65F-AAFA-4518-94E7-A0399D1BAA12",
                    UserId = "30627936-ad51-4640-b492-88d8c3f0690d"
                }
            );
        }
    }
}

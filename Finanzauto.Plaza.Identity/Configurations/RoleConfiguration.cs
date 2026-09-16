using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finanzauto.Plaza.Identity.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
                new IdentityRole
                {
                    Id = "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                    Name = "Administrator",
                    NormalizedName = "ADMINISTRATOR"
                },
                new IdentityRole
                {
                    Id = "2AFAAFDE-163C-4380-9705-507EEE6E66CA",
                    Name = "Provider",
                    NormalizedName = "PROVIDER"
                },
                new IdentityRole
                {
                    Id = "0FEDD65F-AAFA-4518-94E7-A0399D1BAA12",
                    Name = "Manager",
                    NormalizedName = "MANAGER"
                },
                new IdentityRole
                {
                    Id = "5f0880c9-2efa-41f3-8bc9-e7574d49dc4d",
                    Name = "External",
                    NormalizedName = "EXTERNAL"
                }
            );
        }
    }
}

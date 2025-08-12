
using SurveyBasket.Api.Abstractions.Consts;

namespace SurveyBasket.Api.Presistence.EntitiesConfigurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            // seed different roles admin and member 
            builder.HasData([
                new ApplicationRole
                {
                    Id=DefaultRoles.AdminRoleId,
                    Name=DefaultRoles.Admin,
                    NormalizedName = DefaultRoles.Admin.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.AdminRoleConcurrencyStamp
                },
                new ApplicationRole
                {
                    Id = DefaultRoles.MemberRoleId,
                    Name = DefaultRoles.Member,
                    NormalizedName = DefaultRoles.Member.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.MemberRoleConcurrencyStamp,
                    IsDefault = true
                }
            ]);
        }
    }
}

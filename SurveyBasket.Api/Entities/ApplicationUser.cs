using Microsoft.AspNetCore.Identity;
using System.Security.Principal;

namespace SurveyBasket.Api.Entities
{
    public sealed class ApplicationUser:IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public List<RefreshToken> RefreshTokens { get; set; } = [];
    }
}

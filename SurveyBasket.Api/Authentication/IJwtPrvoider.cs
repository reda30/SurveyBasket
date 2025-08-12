namespace SurveyBasket.Api.Authentication
{
    public interface IJwtPrvoider
    {
        (string token, int expiresIn) GenerateToken(ApplicationUser user, IEnumerable<string> roles, IEnumerable<string> permissions);
        string? ValidateToken(string token);
    }
}

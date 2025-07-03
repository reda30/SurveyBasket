namespace SurveyBasket.Api.Authentication
{
    public interface IJwtPrvoider
    {
        (string token, int expiresIn) GenerateToken(ApplicationUser user);
        string? ValidateToken(string token);
    }
}

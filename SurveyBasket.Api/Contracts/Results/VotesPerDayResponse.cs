namespace SurveyBasket.Api.Results
{
    public record VotesPerDayResponse(
     DateOnly Date,
     int NumberOfVotes
 );
}

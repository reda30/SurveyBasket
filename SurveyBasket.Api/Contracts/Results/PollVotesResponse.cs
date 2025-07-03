namespace SurveyBasket.Api.Results
{
    public record PollVotesResponse(
        string Title,
        IEnumerable<VoteResponse> Votes
    );
}

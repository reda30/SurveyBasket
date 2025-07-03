namespace SurveyBasket.Api.Services
{
    public interface IPollService
    {
        public Task<IEnumerable<PollResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        public Task< Result<PollResponse>> GetAsync(int id , CancellationToken cancellationToken = default);
        Task<IEnumerable<PollResponse>> GetCurrentAsync(CancellationToken cancellationToken = default);

        public Task<Result<PollResponse>> AddAsync( PollRequest request,CancellationToken cancellationToken=default);
        public Task< Result > UpdateAsync(int id, PollRequest request, CancellationToken cancellationToken=default);
        public Task<Result> DeleteAsync(int id, CancellationToken cancellationToken=default);
        public Task<Result> TogglePublishStatusAsync(int id, CancellationToken cancellationToken = default);



    }
}
 
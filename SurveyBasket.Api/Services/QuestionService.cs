using Mapster;
using SurveyBasket.Api.Contracts.Common;
using SurveyBasket.Api.Contracts.Questions;
using System.Linq.Dynamic.Core;
namespace SurveyBasket.Api.Services
{
    public class QuestionService(ApplicationDbContext context ,ICacheService cacheService,ILogger<QuestionService> logger ) : IQuestionService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ILogger _logger = logger;
        private const string _cachePrefix = "avalibaleQuestions";
        public async Task<Result<PaginatedList<QuestionResponse>>> GetAllAsync(int pollId,RequestFilters requestFilters, CancellationToken cancellationToken = default)
        {
            var pollIsExists = await _context.Polls.AnyAsync(x => x.Id == pollId, cancellationToken: cancellationToken);

            if (!pollIsExists)
                return Result.Failure<PaginatedList<QuestionResponse>>(PollErrors.PollNotFound);

            var query = _context.Questions
                .Where(x => x.PollId == pollId && (string.IsNullOrEmpty(requestFilters.SearchValue)) || x.Content.Contains(requestFilters.SearchValue));

            if (!string.IsNullOrEmpty(requestFilters.SortColumn))
            {
                query = query.OrderBy($"{requestFilters.SortColumn} {requestFilters.SortDirection}");
            }

            var source=query
                            .Include(x => x.Answers)
                            .ProjectToType<QuestionResponse>()
                            .AsNoTracking();

            var questions = await PaginatedList<QuestionResponse>.CreateAsync(source, requestFilters.PageNumber, requestFilters.PageSize);

            return Result.Success(questions);
        }
        public async Task<Result<QuestionResponse>> GetAsync(int pollId, int id, CancellationToken cancellationToken = default)
        {
            var question = await _context.Questions
                .Where(x => x.PollId == pollId && x.Id == id)
                .Include(x => x.Answers)
                .ProjectToType<QuestionResponse>()
                .AsNoTracking()
                .SingleOrDefaultAsync(cancellationToken);

            if (question is null)
                return Result.Failure<QuestionResponse>(QuestionErrors.QuestionNotFound);

            return Result.Success(question);
        }
        public async Task<Result<IEnumerable<QuestionResponse>>> GetAvailableAsync(int pollId, string userId, CancellationToken cancellationToken = default)
        {
            //var hasVote = await _context.Votes.AnyAsync(x => x.PollId == pollId && x.UserId == userId, cancellationToken);

            //if (hasVote)
            //    return Result.Failure<IEnumerable<QuestionResponse>>(VoteErrors.DuplicatedVote);

            //var pollIsExists = await _context.Polls.AnyAsync(x => x.Id == pollId && x.IsPublished && x.StartsAt <= DateOnly.FromDateTime(DateTime.UtcNow) && x.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow), cancellationToken);

            //if (!pollIsExists)
            //    return Result.Failure<IEnumerable<QuestionResponse>>(PollErrors.PollNotFound);

            var cachkey = $"{_cachePrefix} -{pollId}";

            var cacheQuestions = await _cacheService.GetAsync<IEnumerable<QuestionResponse>> (cachkey, cancellationToken);

            IEnumerable<QuestionResponse> questions = [];

            if(cacheQuestions is null)
            {
                _logger.LogInformation("Select Questions From Database");
                questions = await _context.Questions
                .Where(x => x.PollId == pollId && x.IsActive)
                .Include(x => x.Answers)
                .Select(q => new QuestionResponse(
                    q.Id,
                    q.Content,
                    q.Answers.Where(a => a.IsActive).Select(a => new Contracts.Answers.AnswerResponse(a.Id, a.Content))
                ))
                .AsNoTracking()
                .ToListAsync(cancellationToken);
               await _cacheService.SetAsync(cachkey, questions);
            }

            else
            {
                _logger.LogInformation("Get Questions From cache");

                questions = cacheQuestions;
            }

            return Result.Success<IEnumerable<QuestionResponse>>(questions);
        }


        public async Task<Result<QuestionResponse>> AddAsync(int pollId, QuestionRequest request, CancellationToken cancellationToken = default)
        {
            var pollsExists =await _context.Polls.AnyAsync(x => x.Id == pollId , cancellationToken:cancellationToken);

            if (!pollsExists) return Result.Failure<QuestionResponse>(PollErrors.PollNotFound);
           
            var questionExists  = await _context.Questions.AnyAsync(x=>x.Content ==request.Content &&  x.Id == pollId , cancellationToken: cancellationToken);
            
            if(questionExists) return Result.Failure<QuestionResponse>(QuestionErrors.DuplicatedQuestionContent);

            var question = request.Adapt<Question>();

            question.PollId=pollId;


            await _context.AddAsync(question, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            await _cacheService.RemoveAsync($"{_cachePrefix} -{pollId}");

            return Result.Success(question.Adapt<QuestionResponse>());

        }

        public async Task<Result> UpdateAsync(int pollId, int id, QuestionRequest request, CancellationToken cancellationToken = default)
        {
            var questionIsExists = await _context.Questions
                .AnyAsync(x => x.PollId == pollId
                    && x.Id != id
                    && x.Content == request.Content,
                    cancellationToken
                );

            if (questionIsExists)
                return Result.Failure(QuestionErrors.DuplicatedQuestionContent);

            var question = await _context.Questions
                .Include(x => x.Answers)
                .SingleOrDefaultAsync(x => x.PollId == pollId && x.Id == id, cancellationToken);

            if (question is null)
                return Result.Failure(QuestionErrors.QuestionNotFound);

            question.Content = request.Content;

            //current answers
            var currentAnswers = question.Answers.Select(x => x.Content).ToList();

            //add new answer
            var newAnswers = request.Answers.Except(currentAnswers).ToList();

            newAnswers.ForEach(answer =>
            {
                question.Answers.Add(new Answer { Content = answer });
            });

            question.Answers.ToList().ForEach(answer =>
            {
                answer.IsActive = request.Answers.Contains(answer.Content);
            });

            await _context.SaveChangesAsync(cancellationToken);

            await _cacheService.RemoveAsync($"{_cachePrefix} -{pollId}");

            return Result.Success();
        }


        public async Task<Result> ToggleStatusAsync(int pollId,int id, CancellationToken cancellationToken = default)
        {
            var question = await _context.Questions.SingleOrDefaultAsync(x => x.PollId == pollId && x.Id == id, cancellationToken);

            if (question is null)
                return Result.Failure(QuestionErrors.QuestionNotFound);

            question.IsActive = !question.IsActive;

            await _context.SaveChangesAsync(cancellationToken);
            await _cacheService.RemoveAsync($"{_cachePrefix} -{pollId}");

            return Result.Success();
        }
    }
}

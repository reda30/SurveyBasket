
using SurveyBasket.Api.Models;

namespace SurveyBasket.Api.Services
{
    public class PollService : IPollService
    {
        private  static readonly List<Poll> _Polls = [
           new Poll
           {
               Id = 1,
               Title = "Poll 1",
               Description = "first poll"
           },
            new Poll
            {
                Id = 2,
                Title = "Second Poll",
                Description = "my seconde poll"
            }
           ];
        public IEnumerable<Poll> GetAll() => _Polls;

        
        public Poll? Get(int id)=> _Polls.SingleOrDefault(x => x.Id == id);

        public Poll Add(Poll poll)
        {
            poll.Id = _Polls.Count+ 1;
            _Polls.Add(poll);
            return poll;
        }

        public bool Update(int id, Poll poll)
        {
            var currentPoll = Get(id);
            if(currentPoll is null ) return false;
            currentPoll.Title = poll.Title; 
            currentPoll.Description = poll.Description;
            return true;
        }

        public bool Delete(int id)
        {
            var poll = Get(id);
            if (poll is null) return false;
            _Polls.Remove(poll);
            return true;
        }
    }
}

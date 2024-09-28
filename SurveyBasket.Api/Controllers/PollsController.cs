using Mapster;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SurveyBasket.Api.Contracts.Requests;
using SurveyBasket.Api.Contracts.Responses;

namespace SurveyBasket.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PollsController(IPollService pollService) : ControllerBase
    {

        private readonly IPollService _pollService = pollService;

        [HttpGet("")]
        public IActionResult GetAll()
        {
            var polls= _pollService.GetAll();
            var response = polls.Adapt<IEnumerable<PollResponse>>();
            return Ok(response);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id )
        {
            var poll = _pollService.Get(id);
            if (poll is null) return NotFound();
            var response = poll.Adapt<PollResponse>();
            return Ok(response);
        }
        [HttpPost("")]
        public IActionResult Add(CreatePollRequest request)
        {
         
           var newpoll = _pollService.Add(request.Adapt<Poll>());

            return CreatedAtAction(nameof(Get),new {id=newpoll.Id},newpoll);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id ,CreatePollRequest request)
        {
            var isUpdated = _pollService.Update(id, request.Adapt<Poll>());
            if (!isUpdated) return NotFound();

            // status code should return if item is updated 204 
            return NoContent();

        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id )
        {
            var isDeleted = _pollService.Delete(id);
            if (!isDeleted) return NotFound();
            return NoContent();


        }
    }
}

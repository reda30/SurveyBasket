
namespace SurveyBasket.Api.Contracts.Validations
{
    public class CreatePollRequestValidator:AbstractValidator<CreatePollRequest>
    {
        public CreatePollRequestValidator()
        {
            RuleFor(poll=>poll.Title).NotEmpty().WithMessage("Title is required please enter valid Title");
        }

    }
}

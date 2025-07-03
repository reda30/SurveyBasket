
using FluentValidation;

namespace SurveyBasket.Api.Contracts.Poll
{
    public class PollRequestValidator : AbstractValidator<PollRequest>
    {
        public PollRequestValidator()
        {
            RuleFor(x => x.Title).NotEmpty().Length(3, 100);
            RuleFor(x => x.Summary).Length(3, 100);
            RuleFor(x => x.StartsAt)
                .NotEmpty()
                .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today));
            RuleFor(x => x.EndsAt)
                .NotEmpty();

            RuleFor(x => x)
                .Must(HasValidDate)
                .WithName(nameof(PollRequest.EndsAt))
                .WithMessage("{PropertyName} is must be equal or greater than Start Date");

        }

        public bool HasValidDate(PollRequest poll)
        {
            return poll.EndsAt >= poll.StartsAt;
        }

    }
}

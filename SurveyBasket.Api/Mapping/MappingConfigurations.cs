using Mapster;
using SurveyBasket.Api.Contracts.Responses;

namespace SurveyBasket.Api.Mapping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            //config.NewConfig<Poll, PollResponse>().Map(dist => dist.notes, src => src.Description);
        }
    }
}

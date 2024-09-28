using FluentValidation.AspNetCore;
using Mapster;
using MapsterMapper;
using System.Reflection;

namespace SurveyBasket.Api
{
    public static  class DependencyInjection
    {
        public static IServiceCollection AddDependecies(this IServiceCollection services)
        {
            // Add services to the container.

            services.AddControllers();

            services.AddSwaggerServices()
                    .AddMapsterConfig();

            services.AddFluentValidationConfig();

            services.AddScoped<IPollService, PollService>();

            // scan all the program and any class the implement IValudatior make inject for it in program.cs 
          
            return services;
        }
        public static IServiceCollection AddSwaggerServices(this IServiceCollection services)
        {
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }
        public static IServiceCollection AddMapsterConfig (this IServiceCollection services)
        {
            //add mapster

            var MappingConfig = TypeAdapterConfig.GlobalSettings;
            MappingConfig.Scan(Assembly.GetExecutingAssembly());
            services.AddSingleton<IMapper>(new Mapper(MappingConfig));

            return services;
        }

        public static IServiceCollection AddFluentValidationConfig(this IServiceCollection services)
        {
            //add fluent Validation
            services
                .AddFluentValidationAutoValidation()
                .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            return services;
        }

    }
}

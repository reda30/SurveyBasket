using FluentValidation.AspNetCore;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.SqlServer.Storage.Internal;
using SurveyBasket.Api.Authentication;
using SurveyBasket.Api.Presistence;
using System.Reflection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using SurveyBasket.Authentication;


namespace SurveyBasket.Api
{
    public static  class DependencyInjection
    {
        public static IServiceCollection AddDependecies(this IServiceCollection services , IConfiguration configuration)
        {
            // Add services to the container.

            services.AddAuthConig(configuration);
            services.AddControllers();

            services.AddCors(options =>
            options.AddDefaultPolicy(builder =>
            builder
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowAnyOrigin()
            
            ));
            var connctionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection String [Default Connection] Not found  ");
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connctionString));

            services.AddSwaggerServices()
                    .AddMapsterConfig()
                    .AddFluentValidationConfig();

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IPollService, PollService>();
            services.AddScoped<IQuestionService, QuestionService>();
            services.AddScoped<IVoteService, VoteService>();
            services.AddScoped<IResultService, ResultService>();



            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();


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
        private  static IServiceCollection AddMapsterConfig (this IServiceCollection services)
        {
            //add mapster

            var MappingConfig = TypeAdapterConfig.GlobalSettings;
            MappingConfig.Scan(Assembly.GetExecutingAssembly());
            services.AddSingleton<IMapper>(new Mapper(MappingConfig));

            return services;
        }

        private static IServiceCollection AddFluentValidationConfig(this IServiceCollection services)
        {
            //add fluent Validation
            services
                .AddFluentValidationAutoValidation()
                .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            return services;
        }

        private static IServiceCollection AddAuthConig(this IServiceCollection services,IConfiguration configuration)
        {
            services
             .AddIdentity<ApplicationUser, IdentityRole>()
             .AddEntityFrameworkStores<ApplicationDbContext>();

            services.AddSingleton<IJwtPrvoider, JwtPrvoider>();
            //services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
            services.AddOptions<JwtOptions>()
                .BindConfiguration(JwtOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();


            var jwtSettings = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>();

        

            services.AddAuthentication(options =>
            {
                // to avoid mentions that the we use bearer auth with  every time we use authorize attribute 
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

            }).AddJwtBearer(o =>
            {
                o.SaveToken = true;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.Key!)),
                    ValidIssuer = jwtSettings?.Issuer,
                    ValidAudience = jwtSettings?.Audience

                };
            });
            return services;
        }
    }
}

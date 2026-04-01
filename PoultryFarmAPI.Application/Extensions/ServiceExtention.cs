using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PoultryFarmAPI.Application.Mappers;
using PoultryFarmAPI.Application.Services.User;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;
using PoultryFarmAPI.Application.Utils;
using PoultryFarmAPI.Application.Services.Auth;
using PoultryFarmAPI.Application.Securities;
using MediatR;
using PoultryFarmAPI.Application.Behaviors;
using FluentValidation;
using PoultryFarmAPI.Application.Services.Cattle;
using PoultryFarmAPI.Application.Services.MilkProduction;
using PoultryFarmAPI.Application.Services.MilkProductionService;
using PoultryFarmAPI.Application.Services.Expenses;
using PoultryFarmAPI.Application.Services.MilkSales;


namespace PoultryFarmAPI.Application.Extensions
{
    public static class ServiceExtention
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICattleService, CattleService>();
            services.AddScoped<IExpensesService, ExpensesService>();
            services.AddScoped<IMilkProductionService, MilkProductionService>();
            services.AddScoped<IMilkSales, MilkSales>();
            services.AddScoped<ITokenHandler, TokenGenerationHandler>();

            services.AddAutoMapper(typeof(AppAutoMapperConfig));
            //services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                //config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
            });

            services.Configure<JWTOptions>(configuration.GetSection("JWTOptions"));

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opt =>
                {
                    opt.TokenValidationParameters = new TokenValidationParameters
                    {
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWTOptions:SecretKey"]!)),
                        ValidAudience = configuration["JWTOptions:Audience"],
                        ValidIssuer = configuration["JWTOptions:Issuer"],
                        ValidateIssuer = true,
                        ValidateAudience = true,
                    };
                });

            return services;

        }
    }
}

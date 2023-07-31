using System.Text;

using Application.Contracts.Identity;
using Application.Contracts.Infrastructure;

using CloudinaryDotNet;

using Infrastructure.Codeforces;
using Infrastructure.Identity;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure
{
    public static class InfrastructureServicesRegistration
    {
        public static IServiceCollection ConfigureInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
            services.AddTransient<IJwtFactory, JwtFactory>();
            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<
                ISubStepConstraintSpecificationEvaluator,
                SubStepConstraintSpecificationEvaluator
            >();

            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(o =>
                {
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,
                        ValidIssuer = configuration["JwtSettings:Issuer"],
                        ValidAudience = configuration["JwtSettings:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"]!)
                        ),
                    };
                });

            var cloudinary = new
            {
                NAME = configuration.GetValue<string>("Cloudinary:NAME"),
                API_KEY = configuration.GetValue<string>("Cloudinary:API_KEY"),
                API_SECRET = configuration.GetValue<string>("Cloudinary:API_SECRET"),
            };
            services.AddSingleton(
                new Cloudinary(
                    new Account(cloudinary.NAME, cloudinary.API_KEY, cloudinary.API_SECRET)
                )
            );

            services.AddSingleton<IFileUploader, FileUploader>();

            var codeforces = new
            {
                HandleOrEmail = configuration.GetValue<string>("Codeforces:HandleOrEmail"),
                Password = configuration.GetValue<string>("Codeforces:Password"),
                BaseUrl = configuration.GetValue<string>("Codeforces:BaseUrl"),
            };

            services.AddScoped<IContestLoader>(
                _ =>
                    new ContestLoader(
                        baseUrl: codeforces.BaseUrl,
                        handleOrEmail: codeforces.HandleOrEmail,
                        password: codeforces.Password
                    )
            );

            services.AddScoped<IContestParser, ContestParser>();
            services.AddScoped<IAppUserAccessor, AppUserAccesssor>();

            return services;
        }
    }
}

using System.Text;
using Application.Contracts.Identity;
using Application.Contracts.Infrastructure;
using CloudinaryDotNet;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using CloudinaryDotNet;
using Domain;
using Infrastructure.codeforces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure;

public static class InfrastructureServicesRegistration
{
    public static IServiceCollection ConfigureInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {

        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
        services.AddTransient<IJwtFactory, JwtFactory>();
        services.AddTransient<IAuthService, AuthService>();

        services.AddAuthentication(options =>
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
                    IssuerSigningKey =
                        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"]!))
                };
            });

        // cloudinary
        var cloudinary = new
        {
            Name = configuration.GetValue<string>("Cloudinary:Name"),
            ApiKey = configuration.GetValue<string>("Cloudinary:ApiKey"),
            ApiSecret = configuration.GetValue<string>("Cloudinary:ApiSecret"),
        };

        services.AddSingleton<Cloudinary>(
            new Cloudinary(
                new Account(
                    cloud: cloudinary.Name,
                    apiKey: cloudinary.ApiKey,
                    apiSecret: cloudinary.ApiSecret
                )
            ));

        services.AddSingleton<IFileUploader, FileUploader>();
        
        // codeforces
        var codeforces = new
        {
            HandleOrEmail = configuration.GetValue<string>("Codeforces:HandleOrEmail"),
            Password = configuration.GetValue<string>("Codeforces:Password"),
        };

        services.AddScoped<IContestLoader>(serviceProvider => new ContestLoader(
            handleOrEmail: codeforces.HandleOrEmail,
            password: codeforces.Password
        ));
        services.AddScoped<IContestParser, ContestParser>();

        return services;
    }
}
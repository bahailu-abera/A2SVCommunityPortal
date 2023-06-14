using System.Text;
using Application.Contracts.Identity;
using Application.Contracts.Infrastructure;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using CloudinaryDotNet;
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
            name = configuration.GetValue<string>("Cloudinary:Name"),
            apiKey = configuration.GetValue<string>("Cloudinary:ApiKey"),
            apiSecret = configuration.GetValue<string>("Cloudinary:ApiSecret"),
        };

        services.AddSingleton<Cloudinary>(
            new Cloudinary(
                new Account(
                    cloud: cloudinary.name,
                    apiKey: cloudinary.apiKey,
                    apiSecret: cloudinary.apiSecret
                )
            ));

        services.AddSingleton<IFileUploader, FileUploader>();

        // codeforces
        var codeforces = new
        {
            handleOrEmail = configuration.GetValue<string>("Codeforces:HandleOrEmail"),
            password = configuration.GetValue<string>("Codeforces:Password"),
        };

        services.AddSingleton<ContestLoader>(
            new ContestLoader(
                handleOrEmail: codeforces.handleOrEmail,
                password: codeforces.password));

        services.AddSingleton<ContestParser>();

        return services;
    }
}
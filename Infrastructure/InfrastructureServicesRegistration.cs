using System.Text;
using Application.Contracts.Identity;
using Application.Contracts.Infrastructure;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using CloudinaryDotNet;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure;

public static class InfrastructureServicesRegistration
{
    public static IServiceCollection ConfigureInfrastructureServices(this IServiceCollection services,
        IConfiguration configuration)
    {
            var Cloudinary = new
            {
                NAME = configuration.GetValue<string>("Cloudinary:NAME"),
                API_KEY = configuration.GetValue<string>("Cloudinary:API_KEY"),
                API_SECRET = configuration.GetValue<string>("Cloudinary:API_SECRET"),
            };
            services.AddSingleton<Cloudinary>(
                new Cloudinary(
                    new Account(
                        cloud: Cloudinary.NAME,
                        apiKey: Cloudinary.API_KEY,
                        apiSecret: Cloudinary.API_SECRET
                    )
                ));

        services.AddSingleton<IFileUploader, FileUploader>();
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

        services.AddSingleton<Cloudinary>(
            new Cloudinary(
                new Account(
                    cloud: configuration.GetValue<string>("CLOUDINARY_CLOUD_NAME"),
                    apiKey: configuration.GetValue<string>("CLOUDINARY_CLOUD_NAME"),
                    apiSecret: configuration.GetValue<string>("CLOUDINARY_CLOUD_NAME"))
            ));

        services.AddSingleton<IFileUploader, FileUploader>();

        return services;
    }
}
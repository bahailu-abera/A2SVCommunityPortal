using Application.Contracts.Infrastructure;
using CloudinaryDotNet;
using Infrastructure.codeforces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class InfrastructureServicesRegistration
    {
        public static IServiceCollection ConfigureInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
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
}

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
            var cloudinaryConfig = configuration.GetSection("Cloudinary");
            
            services.AddSingleton<Cloudinary>(
                new Cloudinary(
                    new Account(
                        cloud: cloudinaryConfig.GetValue<string>("CloudName"),
                        apiKey: cloudinaryConfig.GetValue<string>("ApiKey"),
                        apiSecret: cloudinaryConfig.GetValue<string>("ApiSecret"))
                ));

            services.AddSingleton<IFileUploader, FileUploader>();
            
            // codeforces
            var codeforcesConfig = configuration.GetSection("Codeforces");

            services.AddSingleton<ContestLoader>(
                new ContestLoader(
                    handleOrEmail: codeforcesConfig.GetValue<string>("HandleOrEmail"),
                    password: codeforcesConfig.GetValue<string>("Password")));
            
            services.AddSingleton<ContestParser>();

            return services;
        }
    }
}

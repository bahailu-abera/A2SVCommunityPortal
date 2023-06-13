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
            services.AddSingleton<Cloudinary>(
                new Cloudinary(
                    new Account(
                        cloud: configuration.GetValue<string>("CLOUDINARY_CLOUD_NAME"),
                        apiKey: configuration.GetValue<string>("CLOUDINARY_CLOUD_NAME"),
                        apiSecret: configuration.GetValue<string>("CLOUDINARY_CLOUD_NAME"))
                ));
            
            services.AddSingleton<IFileUploader, FileUploader>();
            
            services.AddSingleton<ContestLoader>(
                new ContestLoader(
                    handleOrEmail: configuration.GetValue<string>("CODEFORCES_HANDLE_OR_EMAIL"),
                    password: configuration.GetValue<string>(key: "CODEFORCES_PASSWORD")));

            services.AddSingleton<ContestParser>();

            return services;
        }
    }
}

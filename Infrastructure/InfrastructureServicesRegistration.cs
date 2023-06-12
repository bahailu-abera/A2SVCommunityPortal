using Application.Contracts.Infrastructure;
using CloudinaryDotNet;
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
            
            return services;
        }
    }
}

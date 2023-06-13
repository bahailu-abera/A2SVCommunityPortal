using Application.Contracts.Infrastructure;
using CloudinaryDotNet;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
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
            
            return services;
        }
    }
}

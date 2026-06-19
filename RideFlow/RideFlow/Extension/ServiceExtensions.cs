using RideFlow.Options;

namespace RideFlow.Extension
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddConfiguration(this IServiceCollection services, IConfiguration _configuration)
        {
            services.Configure<JwtOptions>(_configuration.GetSection("JWT"));
            services.Configure<SupabaseOptions>(_configuration.GetSection("Supabase"));

            return services;
        }
    }
}

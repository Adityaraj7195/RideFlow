using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RideFlow.MiddleWares;
using RideFlow.Options;
using Supabase;

namespace RideFlow;
public class StartUp
{
    private readonly IConfiguration _configuration;

    public StartUp(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public void Configure(IApplicationBuilder app,IWebHostEnvironment env)
    {
        app.UseMiddleware<ExceptionMiddleWare>();
        app.UseRouting();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseEndpoints(options =>
        {
            options.MapControllers();
        });
    }

    public void ConfigureServices(IServiceCollection services)
    {

        services.AddControllers(); 

        var jwt = _configuration.GetSection("jwtSettings");
        var key = Encoding.UTF8.GetBytes(jwt.Key);
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = "RideFlowApi",
                    ValidAudience = "RideFlowApi",
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });
        services.AddAuthorization(options =>
        {
            options.AddPolicy("CanManageDrivers", p => p.RequireRole("Admin,Manager"));
            options.AddPolicy("CanOperateRides", p => p.RequireRole("Driver"));
            options.AddPolicy("CanManageUsers", p => p.RequireRole("Admin"));
        });

        
        services.AddSingleton<Client>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<SupabaseOptions>>().Value;
            var client = new Client(options.Url, options.Key);
            client.InitializeAsync().Wait();
            return client;
        });
    }

}

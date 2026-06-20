using RideFlow.Data.Models;
using RideFlow.Options;

namespace RideFlow.Services.Interfaces
{
    public interface IJwtServices
    {
        JwtOptions _jwtOptions { get; }

        string GenerateToken(Users user, string role);
    }
}
using RideFlow.Data.RequestModels;

namespace RideFlow.Services.Interfaces
{
    public interface IAuthServices
    {
        Task<string> SignupDriver(DriverRequest request);
        Task<string> SignupRider(SignupRequest request);
    }
}
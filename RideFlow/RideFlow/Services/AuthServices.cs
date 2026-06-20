using RideFlow.Data.RequestModels;
using RideFlow.Exceptions;
using RideFlow.Services.Interfaces;

namespace RideFlow.Services
{
    public class AuthServices : IAuthServices
    {
        public async Task<string> SignupRider(SignupRequest request)
        {
            if (request is null)
            {
                throw new NotFoundException("Request cannot be empty");
            }



        }
        public async Task<string> SignupDriver(DriverRequest request)
        {

        }
    }
}

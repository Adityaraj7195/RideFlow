using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RideFlow.Data.RequestModels;
using RideFlow.Services.Interfaces;

namespace RideFlow.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthServices _services;

        public AuthController(IAuthServices services)
        {
            _services = services;
        }
        [HttpPost("signup/user")]
        public async Task<IActionResult> SignUpUser(SignupRequest request)
        {
            var token = _services.SignupRider(request);
            return Ok(new
            {
                token
            });
        }

        [HttpPost("signup/driver")]
        public async Task<IActionResult> SignUp(DriverRequest request)
        {
            var token = _services.SignupDriver(request);
            return Ok(new
            {
                token
            });
        }
    }
}

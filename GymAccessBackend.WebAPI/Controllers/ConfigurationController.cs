using GymAccessBackend.Infrastructure.Services;
using GymAccessBackend.WebAPI.Request;
using Microsoft.AspNetCore.Mvc;

namespace GymAccessBackend.WebAPI.Controllers
{
    [ApiController]
    [Route("configuration")]
    public class ConfigurationController : ControllerBase
    {
        private readonly EmailSendingState _emailState;
        private readonly IWebHostEnvironment _environment;

        public ConfigurationController(EmailSendingState emailState, IWebHostEnvironment environment)
        {
            _emailState = emailState;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Get()
        {
            // Unauthenticated, so hidden outside Development.
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            return Ok(new { emailEnabled = _emailState.Enabled });
        }

        [HttpPost]
        public IActionResult Set(SetConfigurationRequest request)
        {
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            _emailState.Enabled = request.EmailEnabled;
            return Ok(new { emailEnabled = _emailState.Enabled });
        }
    }
}

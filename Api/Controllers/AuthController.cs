using Api.Interfaces;
using Api.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IGamificationService _gamificationService;

        public AuthController(IGamificationService gamificationService)
        {
            _gamificationService = gamificationService;
        }

        [HttpPost("/api/auth/register")]
        public async Task<ActionResult> Register(RegisterPlayerRequest request)
        {
            try
            {
                var player = await _gamificationService.RegisterAsync(request);
                return Ok("Регистрация успешна");
            }
            catch (Exception ex)
            {
                return BadRequest(new { code = 400, status = false, message = $"Ошибка регистрации. {ex.Message}" });
            }
        }

        [HttpPost("/api/auth/login")]
        public async Task<ActionResult> UserLogin([FromBody] LoginRequest login)
        {
            try
            {
                var token = await _gamificationService.LoginAsync(login.Email, login.Password);
                return new OkObjectResult(token);
            }
            catch (Exception ex)
            {
                return Unauthorized(new { code = 401, status = false, message = $"Вход не выполнен. {ex.Message}" });
            }
        }

        [HttpGet("/api/test/throw")]
        public async Task<ActionResult> ThrowException()
        {
            throw new Exception("фатальная ошибка");
        }
    }
}

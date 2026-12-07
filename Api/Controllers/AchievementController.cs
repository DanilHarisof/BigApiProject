using Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{
    [ApiController]
    [Authorize]
    public class AchievementController : ControllerBase
    {
        private readonly IGamificationService _gamificationService;

        public AchievementController(IGamificationService gamificationService)
        {
            _gamificationService = gamificationService;
        }

        [HttpGet("api/players/{id}/achievements")]
        public async Task<ActionResult> GetPlayerAchievements(Guid id)
        {
            try
            {
                var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (UserId != id.ToString())
                    return Forbid("Доступ запрещён");

                var playerAchievements = await _gamificationService.GetPlayerAchievementsAsync(id);
                return Ok(playerAchievements);
            }
            catch (Exception ex)
            {
                return NotFound(new {code = 404, status = false, message = $"Игрок не найден. {ex.Message}" });
            }
        }

        [HttpGet("api/achievements")]
        public async Task<ActionResult> GetAllAchievements()
        {
            try
            {
                var allAchievements = await _gamificationService.GetAllAchievementsAsync();
                return Ok(allAchievements);
            }
            catch (Exception ex)
            {
                return BadRequest(new { code = 400, status = false, message = $"Ошибка выполнения запроса. {ex.Message}" });
            }
        }
    }
}

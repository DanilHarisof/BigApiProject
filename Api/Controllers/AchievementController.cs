using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;

namespace Api.Controllers
{
    [ApiController]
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
                var playerAchievements = await _gamificationService.GetPlayerAchievementsAsync(id);
                return new OkObjectResult(playerAchievements);
            }
            catch (Exception ex)
            {
                return new NotFoundObjectResult(ex.Message);
            }
        }

        [HttpGet("api/achievements")]
        public async Task<ActionResult> GetAllAchievements()
        {
            try
            {
                var allAchievements = await _gamificationService.GetAllAchievementsAsync();
                return new OkObjectResult(allAchievements);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(ex.Message);
            }
        }
    }
}

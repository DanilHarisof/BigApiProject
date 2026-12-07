using Api.Interfaces;
using Api.Requests;
using Core.ServiceData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;
using System.Security.Claims;

namespace Api.Controllers
{
    [ApiController]
    [Authorize]
    public class PlayerController : ControllerBase
    {
        private readonly IGamificationService _gamificationService;

        public PlayerController(IGamificationService gamificationService)
        {
            _gamificationService = gamificationService;
        }
        

        [HttpGet("api/players/{id}")]
        public async Task<ActionResult> GetProfile(Guid id)
        {
            try
            {
                var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (UserId != id.ToString())
                    return Forbid("Доступ запрещён");

                var player = await _gamificationService.GetProfileAsync(id);
                return Ok(player);
            }
            catch (Exception ex)
            {
                return NotFound(new { code = 404, status = false, message = $"Игрок не найден. {ex.Message}" });
            }
        }

        [HttpPost("api/players/{id}/xp")]
        public async Task<ActionResult> GrantXP(Guid id, [FromBody] GrantXpRequest request)
        {
            try
            {
                var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (UserId != id.ToString())
                    return Forbid("Доступ запрещён");

                var response = await _gamificationService.GrantXpAsync(id, request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { code = 400, status = false, message = $"Ошибка начисления опыта. {ex.Message}" });
            }
        }

        [HttpGet("api/players/{id}/progress")]
        public async Task<ActionResult> GetProgress(Guid id)
        {
            try
            {
                var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (UserId != id.ToString())
                    return Forbid("Доступ запрещён");

                var leaderboard = await _gamificationService.GetProgressAsync(id);
                return new OkObjectResult(leaderboard);
            }
            catch (Exception ex)
            {
                return NotFound(new { code = 404, status = false, message = $"Игрок не найден. {ex.Message}" });
            }
        }

        [HttpGet("api/leaderboard")]
        public async Task<ActionResult> GetLeaderBoard(int top = 10)
        {
            try
            {
                var leaderboard = await _gamificationService.GetLeaderboardAsync(top);
                return new OkObjectResult(leaderboard);
            }
            catch (Exception ex)
            {
                return BadRequest(new { code = 400, status = false, message = $"Ошибка выполнения. {ex.Message}" });
            }
        }
    }
}

using Api.Interfaces;
using Api.Requests;
using Core.ServiceData;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;

namespace Api.Controllers
{
    [ApiController]
    public class PlayerController : ControllerBase
    {
        private readonly IGamificationService _gamificationService;

        public PlayerController(IGamificationService gamificationService)
        {
            _gamificationService = gamificationService;
        }

        [HttpPost("api/players")]
        public async Task<ActionResult> Register(RegisterPlayerRequest request)
        {
            try
            {
                var player = await _gamificationService.RegisterAsync(request.Nickname);
                return CreatedAtAction(nameof(GetProfile), new { id = player.Id }, player);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(ex.Message);
            }
        }

        [HttpGet("api/players/{id}")]
        public async Task<ActionResult> GetProfile(Guid id)
        {

            try
            {
                var player = await _gamificationService.GetProfileAsync(id);
                return new OkObjectResult(player);
            }
            catch (Exception ex)
            {
                return new NotFoundObjectResult(ex.Message);
            }
        }

        [HttpPost("api/players/{id}/xp")]
        public async Task<ActionResult> GrantXP(Guid id, [FromBody] GrantXpRequest request)
        {
            try
            {
                var response = await _gamificationService.GrantXpAsync(id, request);
                return new OkObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(ex.Message);
            }
        }

        [HttpGet("api/players/{id}/progress")]
        public async Task<ActionResult> GetProgress(Guid id)
        {
            try
            {
                var leaderboard = await _gamificationService.GetProgressAsync(id);
                return new OkObjectResult(leaderboard);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(ex.Message);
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
                return new BadRequestObjectResult(ex.Message);
            }
        }
    }
}

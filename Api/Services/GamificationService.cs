using Api.Interfaces;
using Api.Requests;
using Core;
using Core.Classes;
using Core.Interfaces;
using Core.ServiceData;
using Superpower.Parsers;

namespace Api.Services
{
    public class GamificationService : IGamificationService
    {
        private GamificationEngine engine;
        private ILevelService levelService;
        private List<AchievementDefinition> allAchievements;
        private readonly JwtTokenService _jwtService;

        public GamificationService(GamificationEngine engine, ILevelService levelService, IAchievementEvaluator evaluator, JwtTokenService jwtService)
        {
            this.engine = engine;
            this.levelService = levelService;
            this.allAchievements = evaluator.GetCatalog();
            _jwtService = jwtService;
        }

        public async Task<PlayerProfileResponse> RegisterAsync(RegisterPlayerRequest request)
        {
            var player = engine.RegisterPlayer(request.Nickname, request.Email, request.Password);
            return new PlayerProfileResponse()
            {
                Id = player.Id,
                Level = player.Level,
                NickName = player.NickName,
                TotalXp = player.TotalXP,
            };
        }

        public async Task<LoginResponse> LoginAsync(string email, string password)
        {
            var user = engine.GetUserProfile(email, password);
            var token = _jwtService.CreateToken(user.Id, user.Player.NickName, user.Email, "player");
            return new LoginResponse()
            {
                Token = token.token,
                ExpiresAt = token.expiresAt
            };
        }

        public async Task<PlayerProfileResponse> GetProfileAsync(Guid id)
        {
            var player = engine.GetPlayerProfile(id);
            return new PlayerProfileResponse()
            {
                Id = id,
                Level = player.Level,
                TotalXp = player.TotalXP,
                NickName = player.NickName
            };
        }

        public async Task<GrantXpResponse> GrantXpAsync(Guid id, GrantXpRequest grantXpRequest)
        {
            var player = engine.GetPlayerProfile(id);
            var pastLevel = player.Level;
            var listUnlocked = engine.GrantXp(id, grantXpRequest.Amount, Enum.Parse<XPSources>(grantXpRequest.Source));
            var listUnlockedDomen = new List<AchievementResponse>();

            foreach (var achievement in listUnlocked)
            {
                listUnlockedDomen.Add(new AchievementResponse()
                {
                    Code = achievement.Code,
                    Description = achievement.Description,
                    IsSecret = achievement.IsSecret,
                    Title = achievement.Title,
                    UnlockedAt = DateTime.UtcNow
                });
            }
            return new GrantXpResponse()
            {
                Level = player.Level,
                TotalXP = player.TotalXP,
                LevelUps = player.Level - pastLevel,
                Unlocked = listUnlockedDomen
            };
        }

        public async Task<List<AchievementResponse>> GetPlayerAchievementsAsync(Guid id)
        {
            var list = engine.GetPlayerProfile(id).Achievements.Where(u => u.UnlockedAt != null).ToList();
            var response = new List<AchievementResponse>();
            foreach (var obj in list)
            {
                response.Add(new AchievementResponse()
                {
                    Code = obj.AchievementId,
                    Description = obj.Achievement.Description,
                    IsSecret = obj.Achievement.IsSecret,
                    Progress = obj.Progress,
                    Title = obj.Achievement.Title,
                    UnlockedAt = obj.UnlockedAt
                });
            }
            return response;
        }

        public async Task<List<AchievementResponse>> GetAllAchievementsAsync()
        {
            var list = new List<AchievementResponse>();
            foreach (var item in allAchievements)
            {
                list.Add(new AchievementResponse()
                {
                    Code = item.Code,
                    Description = item.Description,
                    IsSecret = item.IsSecret,
                    Title = item.Title
                });
            }
            return list;
        }

        public async Task<ProgressResponse> GetProgressAsync(Guid id)
        {
            var player = engine.GetPlayerProfile(id);
            return new ProgressResponse()
            {
                CurrentLevel = player.Level,
                CurrentXP = player.TotalXP,
                Percent = levelService.GetProgressToNextLevel(player.TotalXP),
                XpToNextLevel = levelService.GetXpForLevel(player.Level + 1) - player.TotalXP
            };
        }

        public async Task<List<LeaderboardEntryResponse>> GetLeaderboardAsync(int top)
        {
            var list = engine.GetLeaderboard(top);
            var response = new List<LeaderboardEntryResponse>();
            foreach (var obj in list)
            {
                response.Add(new LeaderboardEntryResponse()
                {
                    Level = obj.Level,
                    NickName = obj.NickName,
                    TotalXp = obj.TotalXP
                });
            }
            return response;
        }
    }
}

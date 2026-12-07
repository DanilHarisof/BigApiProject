using Api.Requests;

namespace Api.Interfaces
{
    public interface IGamificationService
    {
        public Task<PlayerProfileResponse> RegisterAsync(RegisterPlayerRequest request);
        public Task<LoginResponse> LoginAsync(string email, string password);
        public Task<PlayerProfileResponse> GetProfileAsync(Guid id);
        public Task<GrantXpResponse> GrantXpAsync(Guid id, GrantXpRequest grantXpRequest);
        public Task<List<AchievementResponse>> GetPlayerAchievementsAsync(Guid id);
        public Task<List<AchievementResponse>> GetAllAchievementsAsync();
        public Task<ProgressResponse> GetProgressAsync(Guid id);
        public Task<List<LeaderboardEntryResponse>> GetLeaderboardAsync(int top);
    }
}
